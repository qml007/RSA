namespace RSATest
{
    partial class FmTest1
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox encryptGroupBox;
        private Label privateKeyLabel;
        private TextBox privateKeyTextBox;
        private Button selectPrivateKeyButton;
        private Label fieldsLabel;
        private TextBox fieldValueTextBox;
        private Button addFieldButton;
        private Button clearFieldsButton;
        private TextBox fieldsDisplayTextBox;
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
            encryptGroupBox = new GroupBox();
            fieldNameSele = new ComboBox();
            privateKeyLabel = new Label();
            privateKeyTextBox = new TextBox();
            selectPrivateKeyButton = new Button();
            fieldsLabel = new Label();
            fieldValueTextBox = new TextBox();
            addFieldButton = new Button();
            clearFieldsButton = new Button();
            fieldsDisplayTextBox = new TextBox();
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
            // 
            // encryptGroupBox
            // 
            encryptGroupBox.Controls.Add(fieldNameSele);
            encryptGroupBox.Controls.Add(privateKeyLabel);
            encryptGroupBox.Controls.Add(privateKeyTextBox);
            encryptGroupBox.Controls.Add(selectPrivateKeyButton);
            encryptGroupBox.Controls.Add(fieldsLabel);
            encryptGroupBox.Controls.Add(fieldValueTextBox);
            encryptGroupBox.Controls.Add(addFieldButton);
            encryptGroupBox.Controls.Add(clearFieldsButton);
            encryptGroupBox.Controls.Add(fieldsDisplayTextBox);
            encryptGroupBox.Controls.Add(encryptButton);
            encryptGroupBox.Location = new Point(12, 12);
            encryptGroupBox.Name = "encryptGroupBox";
            encryptGroupBox.Size = new Size(826, 350);
            encryptGroupBox.TabIndex = 0;
            encryptGroupBox.TabStop = false;
            encryptGroupBox.Text = "加密区（使用私钥生成 License）";
            // 
            // fieldNameSele
            // 
            fieldNameSele.FormattingEnabled = true;
            fieldNameSele.Location = new Point(90, 65);
            fieldNameSele.Name = "fieldNameSele";
            fieldNameSele.Size = new Size(210, 25);
            fieldNameSele.TabIndex = 10;
            // 
            // privateKeyLabel
            // 
            privateKeyLabel.AutoSize = true;
            privateKeyLabel.Location = new Point(18, 32);
            privateKeyLabel.Name = "privateKeyLabel";
            privateKeyLabel.Size = new Size(68, 17);
            privateKeyLabel.TabIndex = 0;
            privateKeyLabel.Text = "私钥文件：";
            // 
            // privateKeyTextBox
            // 
            privateKeyTextBox.Location = new Point(90, 28);
            privateKeyTextBox.Name = "privateKeyTextBox";
            privateKeyTextBox.Size = new Size(600, 23);
            privateKeyTextBox.TabIndex = 1;
            // 
            // selectPrivateKeyButton
            // 
            selectPrivateKeyButton.Location = new Point(700, 27);
            selectPrivateKeyButton.Name = "selectPrivateKeyButton";
            selectPrivateKeyButton.Size = new Size(105, 25);
            selectPrivateKeyButton.TabIndex = 2;
            selectPrivateKeyButton.Text = "选择私钥";
            selectPrivateKeyButton.Click += SelectPrivateKeyButton_Click;
            // 
            // fieldsLabel
            // 
            fieldsLabel.AutoSize = true;
            fieldsLabel.Location = new Point(18, 70);
            fieldsLabel.Name = "fieldsLabel";
            fieldsLabel.Size = new Size(68, 17);
            fieldsLabel.TabIndex = 3;
            fieldsLabel.Text = "添加字段：";
            // 
            // fieldValueTextBox
            // 
            fieldValueTextBox.Location = new Point(306, 67);
            fieldValueTextBox.Name = "fieldValueTextBox";
            fieldValueTextBox.PlaceholderText = "字段值";
            fieldValueTextBox.Size = new Size(323, 23);
            fieldValueTextBox.TabIndex = 5;
            // 
            // addFieldButton
            // 
            addFieldButton.Location = new Point(635, 66);
            addFieldButton.Name = "addFieldButton";
            addFieldButton.Size = new Size(80, 25);
            addFieldButton.TabIndex = 6;
            addFieldButton.Text = "添加字段";
            addFieldButton.Click += AddFieldButton_Click;
            // 
            // clearFieldsButton
            // 
            clearFieldsButton.Location = new Point(725, 66);
            clearFieldsButton.Name = "clearFieldsButton";
            clearFieldsButton.Size = new Size(80, 25);
            clearFieldsButton.TabIndex = 7;
            clearFieldsButton.Text = "清除字段";
            clearFieldsButton.Click += ClearFieldsButton_Click;
            // 
            // fieldsDisplayTextBox
            // 
            fieldsDisplayTextBox.Location = new Point(90, 105);
            fieldsDisplayTextBox.Multiline = true;
            fieldsDisplayTextBox.Name = "fieldsDisplayTextBox";
            fieldsDisplayTextBox.ReadOnly = true;
            fieldsDisplayTextBox.ScrollBars = ScrollBars.Vertical;
            fieldsDisplayTextBox.Size = new Size(715, 185);
            fieldsDisplayTextBox.TabIndex = 8;
            // 
            // encryptButton
            // 
            encryptButton.Location = new Point(700, 305);
            encryptButton.Name = "encryptButton";
            encryptButton.Size = new Size(105, 40);
            encryptButton.TabIndex = 9;
            encryptButton.Text = "加密";
            encryptButton.Click += EncryptButton_Click;
            // 
            // decryptGroupBox
            // 
            decryptGroupBox.Controls.Add(publicKeyLabel);
            decryptGroupBox.Controls.Add(publicKeyTextBox);
            decryptGroupBox.Controls.Add(selectPublicKeyButton);
            decryptGroupBox.Controls.Add(licenseLabel);
            decryptGroupBox.Controls.Add(licenseTextBox);
            decryptGroupBox.Controls.Add(selectLicenseButton);
            decryptGroupBox.Controls.Add(decryptButton);
            decryptGroupBox.Controls.Add(decryptedTextLabel);
            decryptGroupBox.Controls.Add(decryptedTextBox);
            decryptGroupBox.Location = new Point(12, 374);
            decryptGroupBox.Name = "decryptGroupBox";
            decryptGroupBox.Size = new Size(826, 280);
            decryptGroupBox.TabIndex = 1;
            decryptGroupBox.TabStop = false;
            decryptGroupBox.Text = "解密区（使用公钥验证 License）";
            // 
            // publicKeyLabel
            // 
            publicKeyLabel.AutoSize = true;
            publicKeyLabel.Location = new Point(18, 32);
            publicKeyLabel.Name = "publicKeyLabel";
            publicKeyLabel.Size = new Size(68, 17);
            publicKeyLabel.TabIndex = 0;
            publicKeyLabel.Text = "公钥文件：";
            // 
            // publicKeyTextBox
            // 
            publicKeyTextBox.Location = new Point(90, 28);
            publicKeyTextBox.Name = "publicKeyTextBox";
            publicKeyTextBox.Size = new Size(600, 23);
            publicKeyTextBox.TabIndex = 1;
            // 
            // selectPublicKeyButton
            // 
            selectPublicKeyButton.Location = new Point(700, 27);
            selectPublicKeyButton.Name = "selectPublicKeyButton";
            selectPublicKeyButton.Size = new Size(105, 25);
            selectPublicKeyButton.TabIndex = 2;
            selectPublicKeyButton.Text = "选择公钥";
            selectPublicKeyButton.Click += SelectPublicKeyButton_Click;
            // 
            // licenseLabel
            // 
            licenseLabel.AutoSize = true;
            licenseLabel.Location = new Point(18, 68);
            licenseLabel.Name = "licenseLabel";
            licenseLabel.Size = new Size(68, 17);
            licenseLabel.TabIndex = 3;
            licenseLabel.Text = "证书文件：";
            // 
            // licenseTextBox
            // 
            licenseTextBox.Location = new Point(90, 64);
            licenseTextBox.Name = "licenseTextBox";
            licenseTextBox.Size = new Size(600, 23);
            licenseTextBox.TabIndex = 4;
            // 
            // selectLicenseButton
            // 
            selectLicenseButton.Location = new Point(700, 63);
            selectLicenseButton.Name = "selectLicenseButton";
            selectLicenseButton.Size = new Size(105, 25);
            selectLicenseButton.TabIndex = 5;
            selectLicenseButton.Text = "选择 License";
            selectLicenseButton.Click += SelectLicenseButton_Click;
            // 
            // decryptButton
            // 
            decryptButton.Location = new Point(700, 103);
            decryptButton.Name = "decryptButton";
            decryptButton.Size = new Size(105, 40);
            decryptButton.TabIndex = 6;
            decryptButton.Text = "解密";
            decryptButton.Click += DecryptButton_Click;
            // 
            // decryptedTextLabel
            // 
            decryptedTextLabel.AutoSize = true;
            decryptedTextLabel.Location = new Point(18, 111);
            decryptedTextLabel.Name = "decryptedTextLabel";
            decryptedTextLabel.Size = new Size(68, 17);
            decryptedTextLabel.TabIndex = 7;
            decryptedTextLabel.Text = "解密结果：";
            // 
            // decryptedTextBox
            // 
            decryptedTextBox.Location = new Point(90, 108);
            decryptedTextBox.Multiline = true;
            decryptedTextBox.Name = "decryptedTextBox";
            decryptedTextBox.ReadOnly = true;
            decryptedTextBox.ScrollBars = ScrollBars.Vertical;
            decryptedTextBox.Size = new Size(600, 145);
            decryptedTextBox.TabIndex = 8;
            // 
            // FmTest1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 670);
            Controls.Add(encryptGroupBox);
            Controls.Add(decryptGroupBox);
            Name = "FmTest1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RSA License 测试工具";
            Load += FmTest1_Load;
            encryptGroupBox.ResumeLayout(false);
            encryptGroupBox.PerformLayout();
            decryptGroupBox.ResumeLayout(false);
            decryptGroupBox.PerformLayout();
            ResumeLayout(false);
        }
        private ComboBox fieldNameSele;
    }
}
