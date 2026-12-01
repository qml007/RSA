namespace RSABuilder
{
    partial class FmBuilder1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Button generateKeyButton;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            generateKeyButton = new Button();
            SuspendLayout();
            // 
            // generateKeyButton
            // 
            generateKeyButton.Location = new Point(270, 180);
            generateKeyButton.Name = "generateKeyButton";
            generateKeyButton.Size = new Size(260, 50);
            generateKeyButton.TabIndex = 0;
            generateKeyButton.Text = "产生非对称加密钥匙(密钥长度:2048位)";
            generateKeyButton.UseVisualStyleBackColor = true;
            generateKeyButton.Click += GenerateKeyButton_Click;
            // 
            // FmBuilder1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(generateKeyButton);
            Name = "FmBuilder1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RSA 非对称加密钥匙生成器";
            ResumeLayout(false);
        }

        #endregion
    }
}
