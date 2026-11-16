using System.Security.Cryptography;

namespace RSABuilder
{
    public partial class FmBuilder1 : Form
    {
        public FmBuilder1()
        {
            InitializeComponent();
        }

        private void GenerateKeyButton_Click(object? sender, EventArgs e)
        {
            using FolderBrowserDialog folderDialog = new()
            {
                Description = "请选择保存 RSA 公钥和私钥的目标文件夹",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true
            };

            if (folderDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            string publicKeyPath = Path.Combine(folderDialog.SelectedPath, "public_key.pem");
            string privateKeyPath = Path.Combine(folderDialog.SelectedPath, "private_key.pem");

            if (File.Exists(publicKeyPath) || File.Exists(privateKeyPath))
            {
                DialogResult result = MessageBox.Show(
                    "目标文件夹中已存在公钥或私钥文件，是否覆盖？",
                    "确认覆盖",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                {
                    return;
                }
            }

            try
            {
                using RSA rsa = RSA.Create(2048);

                string publicKey = rsa.ExportSubjectPublicKeyInfoPem();
                string privateKey = rsa.ExportPkcs8PrivateKeyPem();

                File.WriteAllText(publicKeyPath, publicKey);
                File.WriteAllText(privateKeyPath, privateKey);

                MessageBox.Show(
                    $"RSA 公钥和私钥已生成：\r\n\r\n{publicKeyPath}\r\n{privateKeyPath}",
                    "生成成功",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"生成 RSA 密钥失败：\r\n{exception.Message}",
                    "操作失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
