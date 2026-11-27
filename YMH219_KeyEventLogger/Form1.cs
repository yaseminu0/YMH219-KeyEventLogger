
using System;
using System.Windows.Forms;
using YMH219_KeyEventLogger.Services;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        private KeyLoggerService loggerService;

        public Form1()
        {
            InitializeComponent();

            loggerService = new KeyLoggerService();

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
        }

        // Record keys only while this application window is active
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!loggerService.IsLogging)
                return;

            string keyName = e.KeyCode.ToString();

            loggerService.AddLog(keyName);

            lstLogs.Items.Add(
                keyName + " - " + DateTime.Now.ToString("HH:mm:ss")
            );
        }

        // Start button
        private void btnStart_Click_1(object sender, EventArgs e)
        {
            loggerService.StartLogging();
            lblStatus.Text = "Status: Recording";
        }

        // Stop button
        private void btnStop_Click_1(object sender, EventArgs e)
        {
            loggerService.StopLogging();
            lblStatus.Text = "Status: Stopped";
        }

        // Clear button
        private void btnClear_Click_1(object sender, EventArgs e)
        {
            loggerService.ClearLogs();
            lstLogs.Items.Clear();
        }

        // Save button
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text Files (*.txt)|*.txt";
                dialog.FileName = "KeyLogs.txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        loggerService.SaveToFile(dialog.FileName);

                        MessageBox.Show(
                            "Logs saved successfully!",
                            "Save",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void listLogs_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void lblPractice_Click(object sender, EventArgs e)
        {

        }

        private void txtPractice_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
