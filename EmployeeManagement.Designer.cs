namespace EmployeeManagement
{
    partial class EmployeeManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeManagement));
            this.streamPlayerControl1 = new WebEye.Controls.WinForms.StreamPlayerControl.StreamPlayerControl();
            this._playButton = new System.Windows.Forms.Button();
            this._stopButton = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.settingMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.cameraToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblCamStatus = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCheckinStatus = new System.Windows.Forms.TextBox();
            this.lblTime0 = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.txtRole = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.picBoxEmployee = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.chkTest = new System.Windows.Forms.CheckBox();
            this.backgroundImage = new System.Windows.Forms.PictureBox();
            this.txtConsole = new System.Windows.Forms.RichTextBox();
            this.lblCheckInOutStatus = new System.Windows.Forms.Label();
            this.txtWarning = new System.Windows.Forms.TextBox();
            this._identifyButton = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this._clearButton = new System.Windows.Forms.Button();
            this._btnEroll = new System.Windows.Forms.Button();
            this._txtEmployeeId = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxEmployee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // streamPlayerControl1
            // 
            this.streamPlayerControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.streamPlayerControl1.BackColor = System.Drawing.Color.Gainsboro;
            this.streamPlayerControl1.Location = new System.Drawing.Point(6, 23);
            this.streamPlayerControl1.Margin = new System.Windows.Forms.Padding(2);
            this.streamPlayerControl1.Name = "streamPlayerControl1";
            this.streamPlayerControl1.Size = new System.Drawing.Size(300, 150);
            this.streamPlayerControl1.TabIndex = 0;
            this.streamPlayerControl1.StreamStarted += new System.EventHandler(this.HandleStreamStartedEvent);
            this.streamPlayerControl1.StreamStopped += new System.EventHandler(this.HandleStreamStoppedEvent);
            this.streamPlayerControl1.StreamFailed += new System.EventHandler<WebEye.Controls.WinForms.StreamPlayerControl.StreamFailedEventArgs>(this.HandleStreamFailedEvent);
            // 
            // _playButton
            // 
            this._playButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._playButton.Location = new System.Drawing.Point(6, 550);
            this._playButton.Margin = new System.Windows.Forms.Padding(2);
            this._playButton.Name = "_playButton";
            this._playButton.Size = new System.Drawing.Size(50, 24);
            this._playButton.TabIndex = 2;
            this._playButton.Text = "Play";
            this._playButton.UseVisualStyleBackColor = true;
            this._playButton.Click += new System.EventHandler(this.playButton_Click);
            // 
            // _stopButton
            // 
            this._stopButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._stopButton.Enabled = false;
            this._stopButton.Location = new System.Drawing.Point(60, 666);
            this._stopButton.Margin = new System.Windows.Forms.Padding(2);
            this._stopButton.Name = "_stopButton";
            this._stopButton.Size = new System.Drawing.Size(50, 24);
            this._stopButton.TabIndex = 3;
            this._stopButton.Text = "Stop";
            this._stopButton.UseVisualStyleBackColor = true;
            this._stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingMenu});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(3, 1, 0, 1);
            this.menuStrip1.Size = new System.Drawing.Size(746, 24);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // settingMenu
            // 
            this.settingMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cameraToolStripMenuItem});
            this.settingMenu.Name = "settingMenu";
            this.settingMenu.Size = new System.Drawing.Size(56, 22);
            this.settingMenu.Text = "Setting";
            // 
            // cameraToolStripMenuItem
            // 
            this.cameraToolStripMenuItem.Name = "cameraToolStripMenuItem";
            this.cameraToolStripMenuItem.Size = new System.Drawing.Size(136, 22);
            this.cameraToolStripMenuItem.Text = "App Setting";
            this.cameraToolStripMenuItem.Click += new System.EventHandler(this.settingToolStripMenuItem_Click);
            // 
            // lblCamStatus
            // 
            this.lblCamStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCamStatus.AutoSize = true;
            this.lblCamStatus.Location = new System.Drawing.Point(114, 671);
            this.lblCamStatus.Margin = new System.Windows.Forms.Padding(2);
            this.lblCamStatus.Name = "lblCamStatus";
            this.lblCamStatus.Size = new System.Drawing.Size(37, 13);
            this.lblCamStatus.TabIndex = 1;
            this.lblCamStatus.Text = "Status";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(2, 322);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 25);
            this.label1.TabIndex = 9;
            this.label1.Text = "ID:";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.Controls.Add(this.lblCheckinStatus);
            this.panel1.Controls.Add(this.lblTime0);
            this.panel1.Controls.Add(this.lblTime);
            this.panel1.Controls.Add(this.txtRole);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.picBoxEmployee);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblName);
            this.panel1.Controls.Add(this.lblId);
            this.panel1.Controls.Add(this.label1);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Location = new System.Drawing.Point(324, 23);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(416, 626);
            this.panel1.TabIndex = 10;
            // 
            // lblCheckinStatus
            // 
            this.lblCheckinStatus.BackColor = System.Drawing.Color.Gainsboro;
            this.lblCheckinStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblCheckinStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCheckinStatus.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblCheckinStatus.Location = new System.Drawing.Point(6, 521);
            this.lblCheckinStatus.Margin = new System.Windows.Forms.Padding(2);
            this.lblCheckinStatus.Multiline = true;
            this.lblCheckinStatus.Name = "lblCheckinStatus";
            this.lblCheckinStatus.ReadOnly = true;
            this.lblCheckinStatus.Size = new System.Drawing.Size(402, 94);
            this.lblCheckinStatus.TabIndex = 23;
            this.lblCheckinStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lblCheckinStatus.WordWrap = false;
            // 
            // lblTime0
            // 
            this.lblTime0.AutoSize = true;
            this.lblTime0.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime0.ForeColor = System.Drawing.Color.Black;
            this.lblTime0.Location = new System.Drawing.Point(2, 465);
            this.lblTime0.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTime0.Name = "lblTime0";
            this.lblTime0.Size = new System.Drawing.Size(109, 25);
            this.lblTime0.TabIndex = 20;
            this.lblTime0.Text = "Thời gian:";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.ForeColor = System.Drawing.Color.Black;
            this.lblTime.Location = new System.Drawing.Point(116, 466);
            this.lblTime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(25, 24);
            this.lblTime.TabIndex = 19;
            this.lblTime.Text = "...";
            // 
            // txtRole
            // 
            this.txtRole.BackColor = System.Drawing.Color.Gainsboro;
            this.txtRole.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRole.ForeColor = System.Drawing.Color.Black;
            this.txtRole.Location = new System.Drawing.Point(142, 416);
            this.txtRole.Margin = new System.Windows.Forms.Padding(2);
            this.txtRole.Multiline = true;
            this.txtRole.Name = "txtRole";
            this.txtRole.ReadOnly = true;
            this.txtRole.Size = new System.Drawing.Size(266, 57);
            this.txtRole.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(2, 416);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 25);
            this.label2.TabIndex = 17;
            this.label2.Text = "Tổ/Bộ Phận:";
            // 
            // picBoxEmployee
            // 
            this.picBoxEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picBoxEmployee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBoxEmployee.Location = new System.Drawing.Point(120, 10);
            this.picBoxEmployee.Margin = new System.Windows.Forms.Padding(2);
            this.picBoxEmployee.Name = "picBoxEmployee";
            this.picBoxEmployee.Size = new System.Drawing.Size(192, 286);
            this.picBoxEmployee.TabIndex = 15;
            this.picBoxEmployee.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(2, 370);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 25);
            this.label3.TabIndex = 14;
            this.label3.Text = "Tên:";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.Black;
            this.lblName.Location = new System.Drawing.Point(78, 371);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(28, 24);
            this.lblName.TabIndex = 13;
            this.lblName.Text = "...";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId.ForeColor = System.Drawing.Color.Black;
            this.lblId.Location = new System.Drawing.Point(78, 322);
            this.lblId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(30, 25);
            this.lblId.TabIndex = 10;
            this.lblId.Text = "...";
            // 
            // chkTest
            // 
            this.chkTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.chkTest.AutoSize = true;
            this.chkTest.Location = new System.Drawing.Point(680, 669);
            this.chkTest.Margin = new System.Windows.Forms.Padding(2);
            this.chkTest.Name = "chkTest";
            this.chkTest.Size = new System.Drawing.Size(61, 17);
            this.chkTest.TabIndex = 11;
            this.chkTest.Text = "Manual";
            this.chkTest.UseVisualStyleBackColor = true;
            this.chkTest.CheckedChanged += new System.EventHandler(this.chkTest_CheckedChanged);
            // 
            // backgroundImage
            // 
            this.backgroundImage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.backgroundImage.Location = new System.Drawing.Point(6, 23);
            this.backgroundImage.Margin = new System.Windows.Forms.Padding(2);
            this.backgroundImage.Name = "backgroundImage";
            this.backgroundImage.Size = new System.Drawing.Size(0, 0);
            this.backgroundImage.TabIndex = 12;
            this.backgroundImage.TabStop = false;
            // 
            // txtConsole
            // 
            this.txtConsole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConsole.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConsole.Location = new System.Drawing.Point(16, 525);
            this.txtConsole.Margin = new System.Windows.Forms.Padding(2);
            this.txtConsole.Name = "txtConsole";
            this.txtConsole.ReadOnly = true;
            this.txtConsole.Size = new System.Drawing.Size(307, 131);
            this.txtConsole.TabIndex = 13;
            this.txtConsole.Text = "Thông tin kiểm lỗi:";
            this.txtConsole.TextChanged += new System.EventHandler(this.txtConsole_TextChanged);
            // 
            // lblCheckInOutStatus
            // 
            this.lblCheckInOutStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCheckInOutStatus.AutoSize = true;
            this.lblCheckInOutStatus.Location = new System.Drawing.Point(324, 672);
            this.lblCheckInOutStatus.Margin = new System.Windows.Forms.Padding(2);
            this.lblCheckInOutStatus.Name = "lblCheckInOutStatus";
            this.lblCheckInOutStatus.Size = new System.Drawing.Size(37, 13);
            this.lblCheckInOutStatus.TabIndex = 14;
            this.lblCheckInOutStatus.Text = "Status";
            // 
            // txtWarning
            // 
            this.txtWarning.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtWarning.BackColor = System.Drawing.Color.Khaki;
            this.txtWarning.Font = new System.Drawing.Font("Microsoft Sans Serif", 42F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWarning.ForeColor = System.Drawing.Color.Red;
            this.txtWarning.Location = new System.Drawing.Point(24, 42);
            this.txtWarning.Margin = new System.Windows.Forms.Padding(2);
            this.txtWarning.Multiline = true;
            this.txtWarning.Name = "txtWarning";
            this.txtWarning.ReadOnly = true;
            this.txtWarning.Size = new System.Drawing.Size(268, 592);
            this.txtWarning.TabIndex = 15;
            // 
            // _identifyButton
            // 
            this._identifyButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._identifyButton.Location = new System.Drawing.Point(160, 550);
            this._identifyButton.Name = "_identifyButton";
            this._identifyButton.Size = new System.Drawing.Size(75, 23);
            this._identifyButton.TabIndex = 16;
            this._identifyButton.Text = "Identify";
            this._identifyButton.UseVisualStyleBackColor = true;
            this._identifyButton.Click += new System.EventHandler(this.identifyButton_Click);
            // 
            // listView1
            // 
            this.listView1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(6, 580);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(452, 133);
            this.listView1.TabIndex = 17;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "ID";
            this.columnHeader1.Width = 300;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Score";
            this.columnHeader2.Width = 100;
            // 
            // _clearButton
            // 
            this._clearButton.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._clearButton.Location = new System.Drawing.Point(320, 550);
            this._clearButton.Name = "_clearButton";
            this._clearButton.Size = new System.Drawing.Size(75, 23);
            this._clearButton.TabIndex = 18;
            this._clearButton.Text = "Clear";
            this._clearButton.UseVisualStyleBackColor = true;
            this._clearButton.Click += new System.EventHandler(this._clearButton_Click);
            // 
            // _btnEroll
            // 
            this._btnEroll.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._btnEroll.Location = new System.Drawing.Point(480, 550);
            this._btnEroll.Name = "_btnEroll";
            this._btnEroll.Size = new System.Drawing.Size(75, 23);
            this._btnEroll.TabIndex = 19;
            this._btnEroll.Text = "Enroll";
            this._btnEroll.UseVisualStyleBackColor = true;
            this._btnEroll.Click += new System.EventHandler(this._btnEroll_Click);
            // 
            // _txtEmployeeId
            // 
            this._txtEmployeeId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._txtEmployeeId.Location = new System.Drawing.Point(560, 580);
            this._txtEmployeeId.Name = "_txtEmployeeId";
            this._txtEmployeeId.Size = new System.Drawing.Size(100, 20);
            this._txtEmployeeId.TabIndex = 20;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(480, 580);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "Employee Id: ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(6, 26);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(633, 357);
            this.pictureBox1.TabIndex = 22;
            this.pictureBox1.TabStop = false;
            // 
            // EmployeeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(746, 552);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this._txtEmployeeId);
            this.Controls.Add(this._btnEroll);
            this.Controls.Add(this._clearButton);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this._identifyButton);
            this.Controls.Add(this.txtConsole);
            this.Controls.Add(this.txtWarning);
            this.Controls.Add(this.lblCheckInOutStatus);
            this.Controls.Add(this.backgroundImage);
            this.Controls.Add(this.chkTest);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblCamStatus);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this._stopButton);
            this.Controls.Add(this._playButton);
            this.Controls.Add(this.streamPlayerControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "EmployeeManagement";
            this.Text = "Employee Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form1_KeyPress);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBoxEmployee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.backgroundImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private WebEye.Controls.WinForms.StreamPlayerControl.StreamPlayerControl streamPlayerControl1;
        private System.Windows.Forms.Button _playButton;
        private System.Windows.Forms.Button _stopButton;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem settingMenu;
        private System.Windows.Forms.ToolStripMenuItem cameraToolStripMenuItem;
        private System.Windows.Forms.Label lblCamStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.PictureBox picBoxEmployee;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkTest;
        private System.Windows.Forms.TextBox txtRole;
        private System.Windows.Forms.Label lblTime0;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.PictureBox backgroundImage;
        private System.Windows.Forms.RichTextBox txtConsole;
        private System.Windows.Forms.Label lblCheckInOutStatus;
        private System.Windows.Forms.TextBox lblCheckinStatus;
        private System.Windows.Forms.TextBox txtWarning;
        private System.Windows.Forms.Button _identifyButton;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Button _clearButton;
        private System.Windows.Forms.Button _btnEroll;
        private System.Windows.Forms.TextBox _txtEmployeeId;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

