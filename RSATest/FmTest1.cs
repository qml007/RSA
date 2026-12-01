using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RSATest
{
    public partial class FmTest1 : Form
    {
        private Dictionary<string, string> fields = new();

        public FmTest1()
        {
            InitializeComponent();
        }

        private async void FmTest1_Load(object sender, EventArgs e)
        {
            //LoadFieldNames();
            await LoadFieldNamesAsync();
        }

        private void LoadFieldNames()
        {
            var fieldNamesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "licenseFieldNames.txt");
            var fieldNames = new List<string>();

            if (!File.Exists(fieldNamesFilePath))
            {
                return; 
            }

            var reader = new StreamReader(fieldNamesFilePath);
            while (!reader.EndOfStream)
            {
                var line = (reader.ReadLine()??string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("---") || line.StartsWith("//"))
                {
                    continue;
                }
                var parts = line.Split("//", StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0)
                {
                    fieldNames.Add(parts[0].Trim());
                }
            }
            this.fieldNameSele.Items.Clear();
            this.fieldNameSele.Items.AddRange(fieldNames.ToArray());
        }

        private async Task LoadFieldNamesAsync()
        {
            try
            {
                var fieldNamesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "licenseFieldNames.txt");
                var fieldNames = new List<string>();
                if (!File.Exists(fieldNamesFilePath))
                {
                    return;
                }

                var lines = await File.ReadAllLinesAsync(fieldNamesFilePath);
                foreach (var line in lines)
                {
                    var trimmedLine = (line ?? string.Empty).Trim();
                    if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("---") || trimmedLine.StartsWith("//"))
                    {
                        continue;
                    }
                    var parts = trimmedLine.Split("//", StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length > 0)
                    {
                        fieldNames.Add(parts[0].Trim());
                    }
                }
                this.fieldNameSele.Items.Clear();
                this.fieldNameSele.Items.AddRange([.. fieldNames]);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载字段名失败：\r\n{ex.Message}", "操作失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectPrivateKeyButton_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new()
            {
                Title = "选择 RSA 私钥文件",
                Filter = "PEM 密钥文件 (*.pem)|*.pem|所有文件 (*.*)|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                privateKeyTextBox.Text = dialog.FileName;
            }
        }

        private void EncryptButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(privateKeyTextBox.Text) ||
                !File.Exists(privateKeyTextBox.Text))
            {
                MessageBox.Show("请选择有效的 RSA 私钥文件。", "参数错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (fields.Count == 0)
            {
                MessageBox.Show("请至少添加一个字段。", "参数错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog saveDialog = new()
            {
                Title = "保存 license 文件",
                Filter = "License 文件 (*.license)|*.license|所有文件 (*.*)|*.*",
                DefaultExt = "license",
                AddExtension = true,
                FileName = "license.license",
                OverwritePrompt = true
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                using RSA rsa = RSA.Create();
                rsa.ImportFromPem(File.ReadAllText(privateKeyTextBox.Text));

                string fieldsJson = JsonSerializer.Serialize(fields);
                byte[] contentBytes = Encoding.UTF8.GetBytes(fieldsJson);
                byte[] signatureBytes = rsa.SignData(
                    contentBytes,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1);

                var fieldsTmp = new Dictionary<string, string>(fields)
                {
                    ["_notice"] = "字段明文仅供参考，修改无效。授权信息以签名验证为准。"
                };

                LicenseDocument license = new()
                {
                    Content = Convert.ToBase64String(contentBytes),
                    Signature = Convert.ToBase64String(signatureBytes),
                    Payload = fieldsTmp
                };

                string json = JsonSerializer.Serialize(license, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                File.WriteAllText(saveDialog.FileName, json, Encoding.UTF8);

                MessageBox.Show(
                    "License 文件生成成功。",
                    "操作成功",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception) when (exception is CryptographicException || exception is IOException || exception is UnauthorizedAccessException)
            {
                MessageBox.Show(
                    $"使用私钥生成 license 文件失败：\r\n{exception.Message}",
                    "操作失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddFieldButton_Click(object? sender, EventArgs e)
        {
            string fieldName = Convert.ToString(fieldNameSele.Text);
            string fieldValue = fieldValueTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(fieldName))
            {
                MessageBox.Show("请输入字段名。", "参数错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(fieldValue))
            {
                MessageBox.Show("请输入字段值。", "参数错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            fields[fieldName] = fieldValue;
            //fieldNameTextBox.Clear();
            fieldValueTextBox.Clear();
            UpdateFieldsDisplay();
        }

        private void ClearFieldsButton_Click(object? sender, EventArgs e)
        {
            fields.Clear();
            // fieldNameTextBox.Clear();
            fieldValueTextBox.Clear();
            fieldsDisplayTextBox.Clear();
        }

        private void UpdateFieldsDisplay()
        {
            fieldsDisplayTextBox.Clear();
            foreach (var kvp in fields)
            {
                fieldsDisplayTextBox.AppendText($"{kvp.Key,-30}\t:\t{kvp.Value}\r\n");
            }
        }

        private void SelectPublicKeyButton_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new()
            {
                Title = "选择 RSA 公钥文件",
                Filter = "PEM 密钥文件 (*.pem)|*.pem|所有文件 (*.*)|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                publicKeyTextBox.Text = dialog.FileName;
            }
        }

        private void SelectLicenseButton_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new()
            {
                Title = "选择 license 文件",
                Filter = "License 文件 (*.license)|*.license|所有文件 (*.*)|*.*",
                CheckFileExists = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                licenseTextBox.Text = dialog.FileName;
            }
        }

        private void DecryptButton_Click(object? sender, EventArgs e)
        {
            decryptedTextBox.Clear();

            if (string.IsNullOrWhiteSpace(publicKeyTextBox.Text) ||
                !File.Exists(publicKeyTextBox.Text))
            {
                MessageBox.Show("请选择有效的 RSA 公钥文件。", "参数错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(licenseTextBox.Text) ||
                !File.Exists(licenseTextBox.Text))
            {
                MessageBox.Show("请选择有效的 license 文件。", "参数错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LicenseDocument? license = JsonSerializer.Deserialize<LicenseDocument>(
                    File.ReadAllText(licenseTextBox.Text));

                if (license is null || string.IsNullOrWhiteSpace(license.Content) ||
                    string.IsNullOrWhiteSpace(license.Signature))
                {
                    throw new InvalidDataException("license 文件格式无效。");
                }

                byte[] contentBytes = Convert.FromBase64String(license.Content);
                byte[] signatureBytes = Convert.FromBase64String(license.Signature);

                using RSA rsa = RSA.Create();
                rsa.ImportFromPem(File.ReadAllText(publicKeyTextBox.Text));

                bool valid = rsa.VerifyData(
                    contentBytes,
                    signatureBytes,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1);

                if (!valid)
                {
                    MessageBox.Show(
                        "license 验证失败：公钥与私钥不匹配，或 license 文件已被修改。",
                        "解密失败",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                string fieldsJson = Encoding.UTF8.GetString(contentBytes);
                Dictionary<string, string>? decodedFields = JsonSerializer.Deserialize<Dictionary<string, string>>(fieldsJson);

                if (decodedFields is not null)
                {
                    StringBuilder displayText = new();
                    foreach (var kvp in decodedFields)
                    {
                        displayText.AppendLine($"{kvp.Key}: {kvp.Value}");
                    }
                    decryptedTextBox.Text = displayText.ToString();
                }

                MessageBox.Show("license 验证成功。", "操作成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception exception) when (exception is CryptographicException || exception is JsonException || exception is FormatException || exception is InvalidDataException || exception is IOException || exception is UnauthorizedAccessException)
            {
                MessageBox.Show(
                    $"license 解密/验证失败：\r\n{exception.Message}",
                    "解密失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private sealed class LicenseDocument
        {
            /// <summary>
            /// Base64 编码的 JSON 字符串，包含所有字段及其值。
            /// </summary>
            public string Content { get; set; } = string.Empty;

            /// <summary>
            /// 签名，使用 RSA 私钥对 Content 进行签名后生成的 Base64 编码字符串。
            /// </summary>
            public string Signature { get; set; } = string.Empty;

            /// <summary>
            /// 明文负载，包含所有字段及其值的 JSON 字符串。仅用于调试和显示目的，不参与签名验证。
            /// </summary>
            public object Payload { get; set; } = new object();
        }

    }
}
