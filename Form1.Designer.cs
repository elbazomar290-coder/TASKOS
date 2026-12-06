namespace TASKOS
{
    partial class MainForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblPath = new System.Windows.Forms.Label();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.dgvFiles = new System.Windows.Forms.DataGridView();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModified = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlOperations = new System.Windows.Forms.Panel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnWrite = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCreateFolder = new System.Windows.Forms.Button();
            this.btnCreateFile = new System.Windows.Forms.Button();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.progressOperation = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblOperationCount = new System.Windows.Forms.Label();
            this.grpDriveInfo = new System.Windows.Forms.GroupBox();
            this.lblDriveFree = new System.Windows.Forms.Label();
            this.lblDriveTotal = new System.Windows.Forms.Label();
            this.lblDriveName = new System.Windows.Forms.Label();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnTestsync = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).BeginInit();
            this.pnlOperations.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.grpDriveInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(80)))), ((int)(((byte)(150)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1080, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(308, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "File & Folder Manager";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.pnlSidebar.Location = new System.Drawing.Point(0, 65);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(200, 580);
            this.pnlSidebar.TabIndex = 1;
            // 
            // lblPath
            // 
            this.lblPath.AutoSize = true;
            this.lblPath.Location = new System.Drawing.Point(220, 95);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(34, 16);
            this.lblPath.TabIndex = 2;
            this.lblPath.Text = "Path";
            // 
            // txtPath
            // 
            this.txtPath.Location = new System.Drawing.Point(270, 90);
            this.txtPath.Name = "txtPath";
            this.txtPath.ReadOnly = true;
            this.txtPath.Size = new System.Drawing.Size(450, 22);
            this.txtPath.TabIndex = 3;
            this.txtPath.Text = "C:\\";
            this.txtPath.TextChanged += new System.EventHandler(this.txtPath_TextChanged);
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(735, 88);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(90, 30);
            this.btnBrowse.TabIndex = 4;
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // dgvFiles
            // 
            this.dgvFiles.AllowUserToAddRows = false;
            this.dgvFiles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFiles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFiles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colType,
            this.colSize,
            this.colModified});
            this.dgvFiles.Location = new System.Drawing.Point(220, 140);
            this.dgvFiles.MultiSelect = false;
            this.dgvFiles.Name = "dgvFiles";
            this.dgvFiles.ReadOnly = true;
            this.dgvFiles.RowHeadersWidth = 51;
            this.dgvFiles.RowTemplate.Height = 24;
            this.dgvFiles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFiles.Size = new System.Drawing.Size(560, 400);
            this.dgvFiles.TabIndex = 5;
            this.dgvFiles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // colName
            // 
            this.colName.HeaderText = "Name";
            this.colName.MinimumWidth = 6;
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colType
            // 
            this.colType.HeaderText = "Type";
            this.colType.MinimumWidth = 6;
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            // 
            // colSize
            // 
            this.colSize.HeaderText = "Size";
            this.colSize.MinimumWidth = 6;
            this.colSize.Name = "colSize";
            this.colSize.ReadOnly = true;
            // 
            // colModified
            // 
            this.colModified.HeaderText = "Modified Date";
            this.colModified.MinimumWidth = 6;
            this.colModified.Name = "colModified";
            this.colModified.ReadOnly = true;
            // 
            // pnlOperations
            // 
            this.pnlOperations.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlOperations.Controls.Add(this.txtSearchName);
            this.pnlOperations.Controls.Add(this.btnSearch);
            this.pnlOperations.Controls.Add(this.btnMove);
            this.pnlOperations.Controls.Add(this.btnCopy);
            this.pnlOperations.Controls.Add(this.btnWrite);
            this.pnlOperations.Controls.Add(this.btnRead);
            this.pnlOperations.Controls.Add(this.btnDelete);
            this.pnlOperations.Controls.Add(this.btnCreateFolder);
            this.pnlOperations.Controls.Add(this.btnCreateFile);
            this.pnlOperations.Location = new System.Drawing.Point(790, 140);
            this.pnlOperations.Name = "pnlOperations";
            this.pnlOperations.Size = new System.Drawing.Size(250, 400);
            this.pnlOperations.TabIndex = 6;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(10, 290);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(123, 42);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search Files";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnMove
            // 
            this.btnMove.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMove.Location = new System.Drawing.Point(137, 162);
            this.btnMove.Name = "btnMove";
            this.btnMove.Size = new System.Drawing.Size(110, 45);
            this.btnMove.TabIndex = 6;
            this.btnMove.Text = "Move File";
            this.btnMove.UseVisualStyleBackColor = true;
            this.btnMove.Click += new System.EventHandler(this.button7_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopy.Location = new System.Drawing.Point(137, 100);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(110, 45);
            this.btnCopy.TabIndex = 5;
            this.btnCopy.Text = "Copy File";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // btnWrite
            // 
            this.btnWrite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWrite.Location = new System.Drawing.Point(137, 36);
            this.btnWrite.Name = "btnWrite";
            this.btnWrite.Size = new System.Drawing.Size(110, 45);
            this.btnWrite.TabIndex = 4;
            this.btnWrite.Text = "Write File";
            this.btnWrite.UseVisualStyleBackColor = true;
            this.btnWrite.Click += new System.EventHandler(this.btnWrite_Click);
            // 
            // btnRead
            // 
            this.btnRead.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRead.Location = new System.Drawing.Point(73, 213);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(110, 45);
            this.btnRead.TabIndex = 3;
            this.btnRead.Text = "Read File";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(3, 162);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 45);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCreateFolder
            // 
            this.btnCreateFolder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateFolder.Location = new System.Drawing.Point(3, 94);
            this.btnCreateFolder.Name = "btnCreateFolder";
            this.btnCreateFolder.Size = new System.Drawing.Size(117, 56);
            this.btnCreateFolder.TabIndex = 1;
            this.btnCreateFolder.Text = "Create Folder";
            this.btnCreateFolder.UseVisualStyleBackColor = true;
            this.btnCreateFolder.Click += new System.EventHandler(this.btnCreateFolder_Click);
            // 
            // btnCreateFile
            // 
            this.btnCreateFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateFile.Location = new System.Drawing.Point(3, 36);
            this.btnCreateFile.Name = "btnCreateFile";
            this.btnCreateFile.Size = new System.Drawing.Size(110, 45);
            this.btnCreateFile.TabIndex = 0;
            this.btnCreateFile.Text = "Create File";
            this.btnCreateFile.UseVisualStyleBackColor = true;
            this.btnCreateFile.Click += new System.EventHandler(this.btnCreateFile_Click);
            // 
            // grpLog
            // 
            this.grpLog.Controls.Add(this.btnTestsync);
            this.grpLog.Controls.Add(this.btnClearLog);
            this.grpLog.Controls.Add(this.rtbLog);
            this.grpLog.Location = new System.Drawing.Point(290, 534);
            this.grpLog.Name = "grpLog";
            this.grpLog.Size = new System.Drawing.Size(650, 170);
            this.grpLog.TabIndex = 7;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Operations Log";
            this.grpLog.Enter += new System.EventHandler(this.grpLog_Enter);
            // 
            // btnClearLog
            // 
            this.btnClearLog.Location = new System.Drawing.Point(510, 25);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(110, 35);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "Clear Log";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // rtbLog
            // 
            this.rtbLog.BackColor = System.Drawing.Color.White;
            this.rtbLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbLog.Location = new System.Drawing.Point(10, 25);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.Size = new System.Drawing.Size(490, 115);
            this.rtbLog.TabIndex = 0;
            this.rtbLog.Text = "";
            this.rtbLog.TextChanged += new System.EventHandler(this.rtbLog_TextChanged);
            // 
            // progressOperation
            // 
            this.progressOperation.Location = new System.Drawing.Point(290, 710);
            this.progressOperation.Name = "progressOperation";
            this.progressOperation.Size = new System.Drawing.Size(400, 20);
            this.progressOperation.TabIndex = 8;
            this.progressOperation.Click += new System.EventHandler(this.progressOperation_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(227, 728);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(57, 16);
            this.lblStatus.TabIndex = 9;
            this.lblStatus.Text = "Ready...";
            this.lblStatus.Click += new System.EventHandler(this.lblStatus_Click);
            // 
            // lblOperationCount
            // 
            this.lblOperationCount.AutoSize = true;
            this.lblOperationCount.Location = new System.Drawing.Point(696, 728);
            this.lblOperationCount.Name = "lblOperationCount";
            this.lblOperationCount.Size = new System.Drawing.Size(116, 16);
            this.lblOperationCount.TabIndex = 10;
            this.lblOperationCount.Text = "Operation Count: 0";
            this.lblOperationCount.Click += new System.EventHandler(this.lblOperationCount_Click);
            // 
            // grpDriveInfo
            // 
            this.grpDriveInfo.Controls.Add(this.lblDriveFree);
            this.grpDriveInfo.Controls.Add(this.lblDriveTotal);
            this.grpDriveInfo.Controls.Add(this.lblDriveName);
            this.grpDriveInfo.Location = new System.Drawing.Point(0, 651);
            this.grpDriveInfo.Name = "grpDriveInfo";
            this.grpDriveInfo.Size = new System.Drawing.Size(200, 150);
            this.grpDriveInfo.TabIndex = 0;
            this.grpDriveInfo.TabStop = false;
            this.grpDriveInfo.Text = "Drive Information";
            this.grpDriveInfo.Enter += new System.EventHandler(this.grpDriveInfo_Enter);
            // 
            // lblDriveFree
            // 
            this.lblDriveFree.AutoSize = true;
            this.lblDriveFree.Location = new System.Drawing.Point(6, 77);
            this.lblDriveFree.Name = "lblDriveFree";
            this.lblDriveFree.Size = new System.Drawing.Size(78, 16);
            this.lblDriveFree.TabIndex = 2;
            this.lblDriveFree.Text = "Free Space";
            // 
            // lblDriveTotal
            // 
            this.lblDriveTotal.AutoSize = true;
            this.lblDriveTotal.Location = new System.Drawing.Point(6, 48);
            this.lblDriveTotal.Name = "lblDriveTotal";
            this.lblDriveTotal.Size = new System.Drawing.Size(84, 16);
            this.lblDriveTotal.TabIndex = 1;
            this.lblDriveTotal.Text = "Total Space:";
            // 
            // lblDriveName
            // 
            this.lblDriveName.AutoSize = true;
            this.lblDriveName.Location = new System.Drawing.Point(6, 18);
            this.lblDriveName.Name = "lblDriveName";
            this.lblDriveName.Size = new System.Drawing.Size(54, 16);
            this.lblDriveName.TabIndex = 0;
            this.lblDriveName.Text = "Drive C:";
            this.lblDriveName.Click += new System.EventHandler(this.lblDriveName_Click);
            // 
            // txtSearchName
            // 
            this.txtSearchName.Location = new System.Drawing.Point(12, 355);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(213, 22);
            this.txtSearchName.TabIndex = 8;
            this.txtSearchName.Text = "Write File Name:";
            // 
            // backgroundWorker1
            // 
            this.backgroundWorker1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backgroundWorker1_DoWork);
            // 
            // btnTestsync
            // 
            this.btnTestsync.Location = new System.Drawing.Point(512, 66);
            this.btnTestsync.Name = "btnTestsync";
            this.btnTestsync.Size = new System.Drawing.Size(110, 45);
            this.btnTestsync.TabIndex = 11;
            this.btnTestsync.Text = "Test synchronization";
            this.btnTestsync.UseVisualStyleBackColor = true;
            this.btnTestsync.Click += new System.EventHandler(this.btnTestsync_Click_1);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 753);
            this.Controls.Add(this.grpDriveInfo);
            this.Controls.Add(this.lblOperationCount);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.progressOperation);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.pnlOperations);
            this.Controls.Add(this.dgvFiles);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtPath);
            this.Controls.Add(this.lblPath);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new System.Drawing.Size(1100, 800);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "File & Folder Manager";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFiles)).EndInit();
            this.pnlOperations.ResumeLayout(false);
            this.pnlOperations.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpDriveInfo.ResumeLayout(false);
            this.grpDriveInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.TextBox txtPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModified;
        private System.Windows.Forms.Panel pnlOperations;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnWrite;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCreateFolder;
        private System.Windows.Forms.Button btnCreateFile;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.ProgressBar progressOperation;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblOperationCount;
        private System.Windows.Forms.GroupBox grpDriveInfo;
        private System.Windows.Forms.Label lblDriveFree;
        private System.Windows.Forms.Label lblDriveTotal;
        private System.Windows.Forms.Label lblDriveName;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btnTestsync;
    }
}

