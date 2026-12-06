using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TASKOS
{
    public partial class MainForm : Form
    {
        private int testCounter = 0;
        private readonly object counterLock = new object();
        private int operationsCount = 0;
        private readonly object LogLock= new object();

        public MainForm()
        {
            InitializeComponent();

            backgroundWorker1.RunWorkerCompleted += Worker_RunWorkerCompleted;
            btnBrowse.Click += btnBrowse_Click;
            btnClearLog.Click += btnClearLog_Click;

            dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvFiles.MultiSelect = false;
            dgvFiles.ReadOnly = true;
            dgvFiles.AllowUserToAddRows = false;

            lblStatus.Text = "Ready...";
            lblOperationCount.Text = "Operations Count: 0";
            btnCreateFile.Click += btnCreateFile_Click;
            btnCreateFolder.Click += btnCreateFolder_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private string AskForName(string title, string message)
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 400;
                prompt.Height = 160;
                prompt.Text = title;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lbl = new Label();
                lbl.Text = message;
                lbl.Left = 10;
                lbl.Top = 15;
                lbl.AutoSize = true;

                TextBox txt = new TextBox();
                txt.Left = 10;
                txt.Top = 45;
                txt.Width = 360;

                Button btnOK = new Button();
                btnOK.Text = "OK";
                btnOK.Left = 190;
                btnOK.Top = 80;
                btnOK.DialogResult = DialogResult.OK;

                Button btnCancel = new Button();
                btnCancel.Text = "Cancel";
                btnCancel.Left = 280;
                btnCancel.Top = 80;
                btnCancel.DialogResult = DialogResult.Cancel;

                prompt.Controls.Add(lbl);
                prompt.Controls.Add(txt);
                prompt.Controls.Add(btnOK);
                prompt.Controls.Add(btnCancel);

                prompt.AcceptButton = btnOK;
                prompt.CancelButton = btnCancel;

                if (prompt.ShowDialog(this) == DialogResult.OK)
                    return txt.Text.Trim();

                return null;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (dgvFiles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a file first!");
                return;
            }

            string name = dgvFiles.SelectedRows[0]
                .Cells[0].Value.ToString();

            string sourcePath = Path.Combine(txtPath.Text, name);

            if (!File.Exists(sourcePath))
            {
                MessageBox.Show("File not found!");
                return;
            }

            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select destination folder";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string destinationPath =
                            Path.Combine(dialog.SelectedPath, name);

                        File.Move(sourcePath, destinationPath);

                        LogOperation("Moved File: " + name);

                        LoadFiles(txtPath.Text);

                        MessageBox.Show("File moved successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Move Error: " + ex.Message);
                    }
                }
            }
        }

        private void lblOperationCount_Click(object sender, EventArgs e)
        {

        }

        private void lblDriveName_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
               try
    {
        using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
        {
            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = folderDialog.SelectedPath;

                if (Directory.Exists(selectedPath))
                {
                    txtPath.Text = selectedPath;

                    LoadFiles(selectedPath);

                    LogOperation("Folder selected: " + selectedPath);
                }
                else
                {
                    MessageBox.Show(
                        "Selected folder does not exist!",
                        "Invalid Path",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }
    }
    catch (UnauthorizedAccessException)
    {
        MessageBox.Show("Access denied to this folder!");
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            "An error occurred: " + ex.Message,
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );

        LogOperation("Browse Error: " + ex.Message);
    }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnCreateFile_Click(object sender, EventArgs e)
        {
            try
            {
                string path = txtPath.Text;

                if (!Directory.Exists(path))
                {
                    MessageBox.Show("Please select a valid folder.");
                    return;
                }

                string name = AskForName("Create File", "Enter file name:");

                if (string.IsNullOrWhiteSpace(name))
                    return;

                if (name != Path.GetFileName(name) ||
                    name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    MessageBox.Show("Invalid file name.");
                    return;
                }

                string filePath = Path.Combine(path, name);

                if (File.Exists(filePath) || Directory.Exists(filePath))
                {
                    MessageBox.Show("This name already exists.");
                    return;
                }

                using (File.Create(filePath))
                {
                }

                LogOperation("File created: " + name);

                LoadFiles(path);

                lblStatus.Text = "File Created Successfully";
                MessageBox.Show("File created successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnWrite_Click(object sender, EventArgs e)
        {
            if (dgvFiles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a file first!");
                return;
            }

            string name = dgvFiles.SelectedRows[0]
                .Cells[0].Value.ToString();

            string path = Path.Combine(txtPath.Text, name);

            if (!File.Exists(path))
            {
                MessageBox.Show("File not found!");
                return;
            }

            FileEditorForm form = new FileEditorForm(path, false);
            form.ShowDialog();

            if (form.WasSaved)
            {
                LogOperation("Write File: " + name);
                LoadFiles(txtPath.Text);
            }
        }

        private void btnCreateFolder_Click(object sender, EventArgs e)
        {
            try
            {
                string path = txtPath.Text;

                if (!Directory.Exists(path))
                {
                    MessageBox.Show("Please select a valid folder.");
                    return;
                }

                string name = AskForName(
                    "Create Folder",
                    "Enter folder name:"
                );

                if (string.IsNullOrWhiteSpace(name))
                    return;

                if (name != Path.GetFileName(name) ||
                    name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    MessageBox.Show("Invalid folder name.");
                    return;
                }

                string folderPath = Path.Combine(path, name);

                if (Directory.Exists(folderPath) || File.Exists(folderPath))
                {
                    MessageBox.Show("This name already exists.");
                    return;
                }

                Directory.CreateDirectory(folderPath);

                LogOperation("Folder created: " + name);

                LoadFiles(path);

                lblStatus.Text = "Folder Created Successfully";

                MessageBox.Show("Folder created successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LogOperation(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => LogOperation(message)));
                return;
            }

            lock (LogLock)
            {
                rtbLog.AppendText(
                    "[" + DateTime.Now.ToString("HH:mm:ss") +
                    "] " + message + Environment.NewLine
                );

                operationsCount++;

                lblOperationCount.Text = "Operations Count: " + operationsCount;
            }
        }
        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (dgvFiles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a file first!");
                return;
            }

            string name = dgvFiles.SelectedRows[0]
                .Cells[0].Value.ToString();

            string sourcePath = Path.Combine(txtPath.Text, name);

            if (!File.Exists(sourcePath))
            {
                MessageBox.Show("File not found!");
                return;
            }

            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select destination folder";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string destinationPath =
                            Path.Combine(dialog.SelectedPath, name);

                        File.Copy(sourcePath, destinationPath, false);

                        LogOperation("Copied File: " + name);

                        MessageBox.Show("File copied successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Copy Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvFiles.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a file or folder.");
                    return;
                }

                string selectedPath =
                    dgvFiles.SelectedRows[0].Tag.ToString();

                string name = Path.GetFileName(selectedPath);

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete " + name + "?\n" +
                    "If it is a folder, all its contents will be deleted.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                    return;

                if (File.Exists(selectedPath))
                {
                    File.Delete(selectedPath);
                }
                else if (Directory.Exists(selectedPath))
                {
                    Directory.Delete(selectedPath, true);
                }
                else
                {
                    MessageBox.Show("File or folder no longer exists.");
                    LoadFiles(txtPath.Text);
                    return;
                }

                LogOperation("Deleted: " + name);

                LoadFiles(txtPath.Text);

                lblStatus.Text = "Deleted Successfully";

                MessageBox.Show("Deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            if (dgvFiles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a file first!");
                return;
            }

            string name = dgvFiles.SelectedRows[0]
                .Cells[0].Value.ToString();

            string path = Path.Combine(txtPath.Text, name);

            if (!File.Exists(path))
            {
                MessageBox.Show("File not found!");
                return;
            }

            FileEditorForm form = new FileEditorForm(path, true);
            form.ShowDialog();

            LogOperation("Read File: " + name);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchName.Text))
            {
                MessageBox.Show("Enter file name first!");
                return;
            }

            if (backgroundWorker1.IsBusy)
            {
                MessageBox.Show("Search is already running!");
                return;
            }

            backgroundWorker1.RunWorkerAsync(
                Path.Combine(txtPath.Text, txtSearchName.Text)
            );
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {

            lock (LogLock)
            {
                rtbLog.Clear();
            }
        }

        private void grpDriveInfo_Enter(object sender, EventArgs e)
        {

        }

        private void rtbLog_TextChanged(object sender, EventArgs e)
        {

        }

        private void grpLog_Enter(object sender, EventArgs e)
        {

        }

        private void progressOperation_Click(object sender, EventArgs e)
        {

        }

        private void txtPath_TextChanged(object sender, EventArgs e)
        {

        }
        private string FormatSize(long bytes)
        {
            if (bytes < 1024)
                return bytes + " B";

            if (bytes < 1024 * 1024)
                return (bytes / 1024.0).ToString("0.00") + " KB";

            if (bytes < 1024L * 1024 * 1024)
                return (bytes / (1024.0 * 1024)).ToString("0.00") + " MB";

            return (bytes / (1024.0 * 1024 * 1024)).ToString("0.00") + " GB";
        }
        private void LoadFiles(string path)
        {
            try
            {
                dgvFiles.Rows.Clear();

                // Display Folders
                string[] directories =
                    Directory.GetDirectories(path);

                foreach (string dir in directories)
                {
                    DirectoryInfo info = new DirectoryInfo(dir);

                    int index = dgvFiles.Rows.Add(
                        info.Name,
                        "Folder",
                        "-",
                        info.LastWriteTime.ToString()
                    );

                    dgvFiles.Rows[index].Tag = dir;
                }

                // Display Files
                string[] files = Directory.GetFiles(path);

                foreach (string file in files)
                {
                    FileInfo info = new FileInfo(file);

                    int index = dgvFiles.Rows.Add(
                        info.Name,
                        info.Extension,
                        FormatSize(info.Length),
                        info.LastWriteTime.ToString()
                    );

                    dgvFiles.Rows[index].Tag = file;
                }

                lblStatus.Text = "Files Loaded Successfully";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "File Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            string searchPath = e.Argument.ToString();

            string directory = Path.GetDirectoryName(searchPath);
            string fileName = Path.GetFileName(searchPath);

            e.Result = Directory.GetFiles(
                directory,
                fileName,
                SearchOption.AllDirectories
            );
        }
        private void Worker_RunWorkerCompleted(
    object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Error != null)
            {
                MessageBox.Show(e.Error.Message);
                return;
            }

            string[] results = (string[])e.Result;

            MessageBox.Show(
                "Found " + results.Length + " files!"
            );
        }
        private void IncrementCounter()
        {
            lock (counterLock)
            {
                testCounter++;
            }
        }
        private void TestSynchronization()
        {
            testCounter = 0;

            progressOperation.Minimum = 0;
            progressOperation.Maximum = 5000;
            progressOperation.Value = 0;

            Task[] tasks = new Task[5];

            for (int i = 0; i < tasks.Length; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        int current;

                        lock (counterLock)
                        {
                            testCounter++;
                            current = testCounter;
                        }

                        if (current % 50 == 0 || current == 5000)
                        {
                            BeginInvoke(new Action(() =>
                            {
                                progressOperation.Value = Math.Min(
                                    current,
                                    progressOperation.Maximum
                                );
                            }));
                        }
                    }
                });
            }

            Task.WhenAll(tasks).ContinueWith(t =>
            {
                BeginInvoke(new Action(() =>
                {
                    progressOperation.Value = 5000;

                    LogOperation(
                        "Synchronization Test Completed: " + testCounter
                    );
                }));
            });
        }
        


        private void btnTestsync_Click_1(object sender, EventArgs e)
        {
            TestSynchronization();


        }
    }
}
