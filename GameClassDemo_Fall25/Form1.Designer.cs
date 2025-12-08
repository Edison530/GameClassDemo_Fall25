namespace GameClassDemo_Fall25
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
            groupBox1 = new GroupBox();
            rdoPlayStation = new RadioButton();
            rdoPC = new RadioButton();
            rdoXbox = new RadioButton();
            cboColor = new ComboBox();
            label1 = new Label();
            btnAddPlatform = new Button();
            lstOut = new ListBox();
            btnExit = new Button();
            btnStartOver = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoPlayStation);
            groupBox1.Controls.Add(rdoPC);
            groupBox1.Controls.Add(rdoXbox);
            groupBox1.Location = new Point(37, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(429, 53);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Platform";
            // 
            // rdoPlayStation
            // 
            rdoPlayStation.AutoSize = true;
            rdoPlayStation.Location = new Point(331, 22);
            rdoPlayStation.Name = "rdoPlayStation";
            rdoPlayStation.Size = new Size(84, 19);
            rdoPlayStation.TabIndex = 2;
            rdoPlayStation.TabStop = true;
            rdoPlayStation.Text = "PlayStation";
            rdoPlayStation.UseVisualStyleBackColor = true;
            rdoPlayStation.CheckedChanged += rdoPlayStation_CheckedChanged;
            // 
            // rdoPC
            // 
            rdoPC.AutoSize = true;
            rdoPC.Location = new Point(179, 22);
            rdoPC.Name = "rdoPC";
            rdoPC.Size = new Size(40, 19);
            rdoPC.TabIndex = 1;
            rdoPC.TabStop = true;
            rdoPC.Text = "PC";
            rdoPC.UseVisualStyleBackColor = true;
            rdoPC.CheckedChanged += rdoPC_CheckedChanged;
            // 
            // rdoXbox
            // 
            rdoXbox.AutoSize = true;
            rdoXbox.Location = new Point(25, 22);
            rdoXbox.Name = "rdoXbox";
            rdoXbox.Size = new Size(52, 19);
            rdoXbox.TabIndex = 0;
            rdoXbox.TabStop = true;
            rdoXbox.Text = "Xbox";
            rdoXbox.UseVisualStyleBackColor = true;
            rdoXbox.CheckedChanged += rdoXbox_CheckedChanged;
            // 
            // cboColor
            // 
            cboColor.FormattingEnabled = true;
            cboColor.Location = new Point(152, 88);
            cboColor.Name = "cboColor";
            cboColor.Size = new Size(156, 23);
            cboColor.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 91);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 2;
            label1.Text = "Game Color";
            // 
            // btnAddPlatform
            // 
            btnAddPlatform.Location = new Point(37, 214);
            btnAddPlatform.Name = "btnAddPlatform";
            btnAddPlatform.Size = new Size(100, 33);
            btnAddPlatform.TabIndex = 3;
            btnAddPlatform.Text = "&Add Platform";
            btnAddPlatform.UseVisualStyleBackColor = true;
            btnAddPlatform.Click += btnAddPlatform_Click;
            // 
            // lstOut
            // 
            lstOut.FormattingEnabled = true;
            lstOut.ItemHeight = 15;
            lstOut.Location = new Point(37, 132);
            lstOut.Name = "lstOut";
            lstOut.Size = new Size(466, 64);
            lstOut.TabIndex = 4;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(423, 214);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(80, 33);
            btnExit.TabIndex = 5;
            btnExit.Text = "&Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnStartOver
            // 
            btnStartOver.Location = new Point(228, 214);
            btnStartOver.Name = "btnStartOver";
            btnStartOver.Size = new Size(94, 33);
            btnStartOver.TabIndex = 6;
            btnStartOver.Text = "&Start Over";
            btnStartOver.UseVisualStyleBackColor = true;
            btnStartOver.Click += btnStartOver_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(539, 268);
            Controls.Add(btnStartOver);
            Controls.Add(btnExit);
            Controls.Add(lstOut);
            Controls.Add(btnAddPlatform);
            Controls.Add(label1);
            Controls.Add(cboColor);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Game Entry Form";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rdoPlayStation;
        private RadioButton rdoPC;
        private RadioButton rdoXbox;
        private ComboBox cboColor;
        private Label label1;
        private Button btnAddPlatform;
        private ListBox lstOut;
        private Button btnExit;
        private Button btnStartOver;
    }
}
