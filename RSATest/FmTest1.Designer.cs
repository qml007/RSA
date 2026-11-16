namespace RSATest
{
    partial class FmTest1
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox encryptGroupBox;
        private Label privateKeyLabel;
        private TextBox privateKeyTextBox;
        private Button selectPrivateKeyButton;
        private Label plainTextLabel;
        private TextBox plainTextTextBox;
        private Button encryptButton;
        private GroupBox decryptGroupBox;
        private Label publicKeyLabel;
        private TextBox publicKeyTextBox;
        private Button selectPublicKeyButton;
        private Label licenseLabel;
        private TextBox licenseTextBox;
        private Button selectLicenseButton;
        private Button decryptButton;
        private Label decryptedTextLabel;
        private TextBox decryptedTextBox;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            encryptGroupBox = new GroupBox();
            privateKeyLabel = new Label();
            privateKeyTextBox = new TextBox();
            selectPrivateKeyButton = new Button();
            plainTextLabel = new Label();
            plainTextTextBox = new TextBox();
            encryptButton = new Button();
            decryptGroupBox = new GroupBox();
            publicKeyLabel = new Label();
            publicKeyTextBox = new TextBox();
            selectPublicKeyButton = new Button();
            licenseLabel = new Label();
            licenseTextBox = new TextBox();
            selectLicenseButton = new Button();
            decryptButton = new Button();
            decryptedTextLabel = new Label();
            decryptedTextBox = new TextBox();
            encryptGroupBox.SuspendLayout();
            decryptGroupBox.SuspendLayout();
            SuspendLayout();

            encryptGroupBox.Controls.Add(privateKeyLabel);
            encryptGroupBox.Controls.Add(privateKeyTextBox);
            encryptGroupBox.Controls.Add(selectPrivateKeyButton);
            encryptGroupBox.Controls.Add(plainTextLabel);
            encryptGroupBox.Controls.Add(plainTextTextBox);
            encryptGroupBox.Controls.Add(encryptButton);
            encryptGroupBox.Location = new Point(12, 12);
            encryptGroupBox.Size = new Size(826, 190);
            encryptGroupBox.Text = "加密区（使用私钥生成 License）";

            privateKeyLabel.AutoSize = true;
            privateKeyLabel.Location = new Point(18, 32);
            privateKeyLabel.Text = "私钥文件：";
            privateKeyTextBox.Location = new Point(90, 28);
            privateKeyTextBox.Size = new Size(600, 23);
            selectPrivateKeyButton.Location = new Point(700, 27);
            selectPrivateKeyButton.Size = new Size(105, 25);
            selectPrivateKeyButton.Text = "选择私钥";
            selectPrivateKeyButton.Click += SelectPrivateKeyButton_Click;

            plainTextLabel.AutoSize = true;
            plainTextLabel.Location = new Point(18, 70);
            plainTextLabel.Text = "输入文本：";
            plainTextTextBox.Location = new Point(90, 67);
            plainTextTextBox.Multiline = true;
            plainTextTextBox.ScrollBars = ScrollBars.Vertical;
            plainTextTextBox.Size = new Size(600, 78);
            encryptButton.Location = new Point(700, 91);
            encryptButton.Size = new Size(105, 40);
            encryptButton.Text = "加密";
            encryptButton.Click += EncryptButton_Click;

            decryptGroupBox.Controls.Add(publicKeyLabel);
            decryptGroupBox.Controls.Add(publicKeyTextBox);
            decryptGroupBox.Controls.Add(selectPublicKeyButton);
            decryptGroupBox.Controls.Add(licenseLabel);
            decryptGroupBox.Controls.Add(licenseTextBox);
            decryptGroupBox.Controls.Add(selectLicenseButton);
            decryptGroupBox.Controls.Add(decryptButton);
            decryptGroupBox.Controls.Add(decryptedTextLabel);
            decryptGroupBox.Controls.Add(decryptedTextBox);
            decryptGroupBox.Location = new Point(12, 214);
            decryptGroupBox.Size = new Size(826, 280);
            decryptGroupBox.Text = "解密区（使用公钥验证 License）";

            publicKeyLabel.AutoSize = true;
            publicKeyLabel.Location = new Point(18, 32);
            publicKeyLabel.Text = "公钥文件：";
            publicKeyTextBox.Location = new Point(90, 28);
            publicKeyTextBox.Size = new Size(600, 23);
            selectPublicKeyButton.Location = new Point(700, 27);
            selectPublicKeyButton.Size = new Size(105, 25);
            selectPublicKeyButton.Text = "选择公钥";
            selectPublicKeyButton.Click += SelectPublicKeyButton_Click;

            licenseLabel.AutoSize = true;
            licenseLabel.Location = new Point(18, 68);
            licenseLabel.Text = "License 文件：";
            licenseTextBox.Location = new Point(90, 64);
            licenseTextBox.Size = new Size(600, 23);
            selectLicenseButton.Location = new Point(700, 63);
            selectLicenseButton.Size = new Size(105, 25);
            selectLicenseButton.Text = "选择 License";
            selectLicenseButton.Click += SelectLicenseButton_Click;

            decryptButton.Location = new Point(700, 103);
            decryptButton.Size = new Size(105, 40);
            decryptButton.Text = "解密";
            decryptButton.Click += DecryptButton_Click;

            decryptedTextLabel.AutoSize = true;
            decryptedTextLabel.Location = new Point(18, 111);
            decryptedTextLabel.Text = "解密结果：";
            decryptedTextBox.Location = new Point(90, 108);
            decryptedTextBox.Multiline = true;
            decryptedTextBox.ReadOnly = true;
            decryptedTextBox.ScrollBars = ScrollBars.Vertical;
            decryptedTextBox.Size = new Size(600, 145);

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 510);
            Controls.Add(encryptGroupBox);
            Controls.Add(decryptGroupBox);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RSA License 测试工具";
            encryptGroupBox.ResumeLayout(false);
            encryptGroupBox.PerformLayout();
            decryptGroupBox.ResumeLayout(false);
            decryptGroupBox.PerformLayout();
            ResumeLayout(false);
        }
    }
}
