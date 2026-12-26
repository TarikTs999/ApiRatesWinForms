namespace ApiRatesWinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnGetRate = new Button();
            lblRate = new Label();
            cmbBase = new ComboBox();
            lstLog = new ListBox();
            timer1 = new System.Windows.Forms.Timer(components);
            btnAuto = new Button();
            btnRunTests = new Button();
            SuspendLayout();
            // 
            // btnGetRate
            // 
            btnGetRate.BackColor = Color.FromArgb(255, 255, 128);
            btnGetRate.BackgroundImageLayout = ImageLayout.Stretch;
            btnGetRate.Font = new Font("Sitka Heading", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnGetRate.Location = new Point(125, 76);
            btnGetRate.Name = "btnGetRate";
            btnGetRate.Size = new Size(138, 42);
            btnGetRate.TabIndex = 0;
            btnGetRate.Text = " Отримати курс";
            btnGetRate.UseVisualStyleBackColor = false;
            btnGetRate.Click += btnGetRate_Click;
            // 
            // lblRate
            // 
            lblRate.AutoSize = true;
            lblRate.Location = new Point(246, 45);
            lblRate.Name = "lblRate";
            lblRate.Size = new Size(17, 15);
            lblRate.TabIndex = 1;
            lblRate.Text = "--";
            lblRate.Click += label1_Click;
            // 
            // cmbBase
            // 
            cmbBase.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBase.FormattingEnabled = true;
            cmbBase.Items.AddRange(new object[] { "USD", "EUR", "PLN" });
            cmbBase.Location = new Point(82, 37);
            cmbBase.Name = "cmbBase";
            cmbBase.Size = new Size(114, 23);
            cmbBase.TabIndex = 2;
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(82, 137);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(229, 94);
            lstLog.TabIndex = 3;
            lstLog.SelectedIndexChanged += lstLog_SelectedIndexChanged;
            // 
            // timer1
            // 
            timer1.Interval = 30000;
            timer1.Tick += timer1_Tick;
            // 
            // btnAuto
            // 
            btnAuto.Location = new Point(152, 248);
            btnAuto.Name = "btnAuto";
            btnAuto.Size = new Size(89, 23);
            btnAuto.TabIndex = 4;
            btnAuto.Text = "Auto: OFF";
            btnAuto.UseVisualStyleBackColor = true;
            btnAuto.Click += btnAuto_Click;
            // 
            // btnRunTests
            // 
            btnRunTests.Location = new Point(152, 277);
            btnRunTests.Name = "btnRunTests";
            btnRunTests.Size = new Size(89, 34);
            btnRunTests.TabIndex = 5;
            btnRunTests.Text = "Run API Tests";
            btnRunTests.UseVisualStyleBackColor = true;
            btnRunTests.Click += btnRunTests_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(84, 172, 190);
            ClientSize = new Size(378, 323);
            Controls.Add(btnRunTests);
            Controls.Add(btnAuto);
            Controls.Add(lstLog);
            Controls.Add(cmbBase);
            Controls.Add(lblRate);
            Controls.Add(btnGetRate);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGetRate;
        private Label lblRate;
        private ComboBox cmbBase;
        private ListBox lstLog;
        private System.Windows.Forms.Timer timer1;
        private Button btnAuto;
        private Button btnRunTests;
    }
}
