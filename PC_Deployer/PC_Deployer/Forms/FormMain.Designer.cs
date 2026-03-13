namespace PC_Deployer.Forms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        // UI 컨트롤 선언
        private System.Windows.Forms.GroupBox gbSettings;
        private System.Windows.Forms.Label lblAdminId;
        private System.Windows.Forms.TextBox txtAdminId;
        private System.Windows.Forms.Label lblAdminPw;
        private System.Windows.Forms.TextBox txtAdminPw;
        private System.Windows.Forms.Label lblDeployDir;
        private System.Windows.Forms.TextBox txtDeployDir;

        private System.Windows.Forms.GroupBox gbGroups;
        private System.Windows.Forms.DataGridView dgvGroups;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPcCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMsiPath;
        private System.Windows.Forms.DataGridViewButtonColumn colBtnBrowse;

        private System.Windows.Forms.GroupBox gbActions;
        private System.Windows.Forms.Button btnGenerateBatch;
        private System.Windows.Forms.Button btnDeploy;

        private System.Windows.Forms.GroupBox gbLog;
        private System.Windows.Forms.RichTextBox rtbLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbSettings = new System.Windows.Forms.GroupBox();
            this.txtDeployDir = new System.Windows.Forms.TextBox();
            this.lblDeployDir = new System.Windows.Forms.Label();
            this.txtAdminPw = new System.Windows.Forms.TextBox();
            this.lblAdminPw = new System.Windows.Forms.Label();
            this.txtAdminId = new System.Windows.Forms.TextBox();
            this.lblAdminId = new System.Windows.Forms.Label();
            this.gbGroups = new System.Windows.Forms.GroupBox();
            this.dgvGroups = new System.Windows.Forms.DataGridView();
            this.colGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPcCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMsiPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBtnBrowse = new System.Windows.Forms.DataGridViewButtonColumn();
            this.gbActions = new System.Windows.Forms.GroupBox();
            this.btnDeploy = new System.Windows.Forms.Button();
            this.btnGenerateBatch = new System.Windows.Forms.Button();
            this.gbLog = new System.Windows.Forms.GroupBox();
            this.rtbLog = new System.Windows.Forms.RichTextBox();

            this.gbSettings.SuspendLayout();
            this.gbGroups.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGroups)).BeginInit();
            this.gbActions.SuspendLayout();
            this.gbLog.SuspendLayout();
            this.SuspendLayout();

            // gbSettings
            this.gbSettings.Controls.Add(this.txtDeployDir);
            this.gbSettings.Controls.Add(this.lblDeployDir);
            this.gbSettings.Controls.Add(this.txtAdminPw);
            this.gbSettings.Controls.Add(this.lblAdminPw);
            this.gbSettings.Controls.Add(this.txtAdminId);
            this.gbSettings.Controls.Add(this.lblAdminId);
            this.gbSettings.Location = new System.Drawing.Point(12, 12);
            this.gbSettings.Name = "gbSettings";
            this.gbSettings.Size = new System.Drawing.Size(760, 60);
            this.gbSettings.TabIndex = 0;
            this.gbSettings.TabStop = false;
            this.gbSettings.Text = "1. 배포 설정";

            // lblAdminId, txtAdminId
            this.lblAdminId.AutoSize = true;
            this.lblAdminId.Location = new System.Drawing.Point(15, 25);
            this.lblAdminId.Name = "lblAdminId";
            this.lblAdminId.Size = new System.Drawing.Size(61, 12);
            this.lblAdminId.Text = "관리자 ID:";
            this.txtAdminId.Location = new System.Drawing.Point(80, 21);
            this.txtAdminId.Size = new System.Drawing.Size(120, 21);
            this.txtAdminId.Text = "DeployAdmin"; // Default

            // lblAdminPw, txtAdminPw
            this.lblAdminPw.AutoSize = true;
            this.lblAdminPw.Location = new System.Drawing.Point(215, 25);
            this.lblAdminPw.Name = "lblAdminPw";
            this.lblAdminPw.Size = new System.Drawing.Size(66, 12);
            this.lblAdminPw.Text = "관리자 PW:";
            this.txtAdminPw.Location = new System.Drawing.Point(285, 21);
            this.txtAdminPw.Size = new System.Drawing.Size(120, 21);
            this.txtAdminPw.PasswordChar = '*';
            this.txtAdminPw.Text = "PassWord123!"; // Default

            // lblDeployDir, txtDeployDir
            this.lblDeployDir.AutoSize = true;
            this.lblDeployDir.Location = new System.Drawing.Point(425, 25);
            this.lblDeployDir.Name = "lblDeployDir";
            this.lblDeployDir.Size = new System.Drawing.Size(81, 12);
            this.lblDeployDir.Text = "배포 디렉토리:";
            this.txtDeployDir.Location = new System.Drawing.Point(510, 21);
            this.txtDeployDir.Size = new System.Drawing.Size(230, 21);
            this.txtDeployDir.Text = "C$\\SW_Update"; // Default

            // gbGroups
            this.gbGroups.Controls.Add(this.dgvGroups);
            this.gbGroups.Location = new System.Drawing.Point(12, 85);
            this.gbGroups.Name = "gbGroups";
            this.gbGroups.Size = new System.Drawing.Size(760, 180);
            this.gbGroups.TabIndex = 1;
            this.gbGroups.TabStop = false;
            this.gbGroups.Text = "2. Group별 설치 프로그램(MSI) 할당";

            // dgvGroups
            this.dgvGroups.AllowUserToAddRows = false;
            this.dgvGroups.AllowUserToDeleteRows = false;
            this.dgvGroups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGroups.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGroupName, this.colPcCount, this.colMsiPath, this.colBtnBrowse});
            this.dgvGroups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGroups.Location = new System.Drawing.Point(3, 17);
            this.dgvGroups.Name = "dgvGroups";
            this.dgvGroups.RowHeadersVisible = false;
            this.dgvGroups.Size = new System.Drawing.Size(754, 160);
            this.dgvGroups.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGroups_CellContentClick);

            this.colGroupName.HeaderText = "Group Name";
            this.colGroupName.Name = "colGroupName";
            this.colGroupName.ReadOnly = true;
            this.colGroupName.Width = 150;

            this.colPcCount.HeaderText = "PC 수";
            this.colPcCount.Name = "colPcCount";
            this.colPcCount.ReadOnly = true;
            this.colPcCount.Width = 80;

            this.colMsiPath.HeaderText = "MSI 파일 경로";
            this.colMsiPath.Name = "colMsiPath";
            this.colMsiPath.Width = 400;

            this.colBtnBrowse.HeaderText = "찾기";
            this.colBtnBrowse.Name = "colBtnBrowse";
            this.colBtnBrowse.Text = "...";
            this.colBtnBrowse.UseColumnTextForButtonValue = true;
            this.colBtnBrowse.Width = 80;

            // gbActions
            this.gbActions.Controls.Add(this.btnDeploy);
            this.gbActions.Controls.Add(this.btnGenerateBatch);
            this.gbActions.Location = new System.Drawing.Point(12, 275);
            this.gbActions.Name = "gbActions";
            this.gbActions.Size = new System.Drawing.Size(760, 65);
            this.gbActions.TabIndex = 2;
            this.gbActions.TabStop = false;
            this.gbActions.Text = "3. 작업 실행";

            // btnGenerateBatch
            this.btnGenerateBatch.Location = new System.Drawing.Point(15, 20);
            this.btnGenerateBatch.Name = "btnGenerateBatch";
            this.btnGenerateBatch.Size = new System.Drawing.Size(350, 35);
            this.btnGenerateBatch.Text = "사전 설정 배치 파일(.bat) 생성";
            this.btnGenerateBatch.Click += new System.EventHandler(this.btnGenerateBatch_Click);

            // btnDeploy
            this.btnDeploy.Location = new System.Drawing.Point(390, 20);
            this.btnDeploy.Name = "btnDeploy";
            this.btnDeploy.Size = new System.Drawing.Size(350, 35);
            this.btnDeploy.Text = "프로그램 일괄 배포 진행";
            this.btnDeploy.Click += new System.EventHandler(this.btnDeploy_Click);

            // gbLog
            this.gbLog.Controls.Add(this.rtbLog);
            this.gbLog.Location = new System.Drawing.Point(12, 350);
            this.gbLog.Name = "gbLog";
            this.gbLog.Size = new System.Drawing.Size(760, 190);
            this.gbLog.TabIndex = 3;
            this.gbLog.TabStop = false;
            this.gbLog.Text = "4. 진행 상황 모니터링 (Log)";

            // rtbLog
            this.rtbLog.BackColor = System.Drawing.Color.Black;
            this.rtbLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbLog.ForeColor = System.Drawing.Color.Lime;
            this.rtbLog.Location = new System.Drawing.Point(3, 17);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(754, 170);

            // FormMain
            this.ClientSize = new System.Drawing.Size(784, 551);
            this.Controls.Add(this.gbLog);
            this.Controls.Add(this.gbActions);
            this.Controls.Add(this.gbGroups);
            this.Controls.Add(this.gbSettings);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "자동 배포 시스템 (Deployer) - 메인";
            this.Load += new System.EventHandler(this.FormMain_Load);

            this.gbSettings.ResumeLayout(false);
            this.gbSettings.PerformLayout();
            this.gbGroups.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGroups)).EndInit();
            this.gbActions.ResumeLayout(false);
            this.gbLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}