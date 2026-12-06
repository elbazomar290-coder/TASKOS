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
    public partial class FileEditorForm : Form
    {
        private string filePath;
        private string originalContent;
        public bool WasSaved { get; private set; }
        public FileEditorForm(string path, bool readOnly)
        {
            InitializeComponent();

            filePath = path;
            WasSaved = false;

            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("File does not exist!");
                    this.Close();
                    return;
                }

                originalContent = File.ReadAllText(filePath);
                rtbContent.Text = originalContent;
                rtbContent.ReadOnly = readOnly;

                btnSave.Visible = !readOnly;

                this.Text = readOnly ? "Read File" : "Write File";
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Access denied to this file!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                this.Close();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (rtbContent.Text == originalContent)
                {
                    MessageBox.Show("No changes were made!");
                    return;
                }
                File.WriteAllText(filePath, rtbContent.Text);

                WasSaved = true;

                MessageBox.Show("File saved successfully!");

                this.Close();
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("You don't have permission to save this file!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save Error: " + ex.Message);
            }
        }
    }
}
    

