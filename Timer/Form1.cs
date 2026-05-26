namespace Timer
{
    using System.Diagnostics;   //stopwatch
    using System.IO;            //file operations
    public partial class Form1 : Form
    {

        private Stopwatch sessionStopwatch = new Stopwatch();
        private TimeSpan totalSavedTime = TimeSpan.Zero; // Stores the total saved time
        private string filePath = Path.Combine(Directory.GetCurrentDirectory(), "..\\..\\", "savedTime.txt");


        public Form1()
        {
            InitializeComponent();



            // Initialize the TextBox
            txtSessionTime.Text = "00:00:00";

            // Load saved time from the file (if it exists)
            LoadSavedTime();
        }

        private void LoadSavedTime()
        {
            if (File.Exists(filePath))
            {
                string savedTimeStr = File.ReadAllText(filePath);
                if (TimeSpan.TryParse(savedTimeStr, out TimeSpan savedTime))
                {
                    totalSavedTime = savedTime;
                    // Update the TextBox with the saved time
                    txtSavedTime.Text = savedTime.ToString(@"hh\:mm\:ss");
                }
            }
            else
            {
                // If the file doesn't exist, clear the TextBox
                txtSavedTime.Text = "00:00:00";
            }
        }



        private void txtSessionTime_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            sessionStopwatch.Start();
            sessionTimer.Start();
        }

        private void btnStop_Click_1(object sender, EventArgs e)
        {
            sessionStopwatch.Stop();
            sessionTimer.Stop();
        }

        private void btnSave_Click_2(object sender, EventArgs e)
        {
            // Add the current session time to the total saved time
            totalSavedTime = totalSavedTime.Add(sessionStopwatch.Elapsed);

            // Save the total time to the file
            File.WriteAllText(filePath, totalSavedTime.ToString());

            // Reset the stopwatch for the next session
            sessionStopwatch.Reset();
            txtSessionTime.Text = "00:00:00";

            // Update the saved time TextBox to show the new total
            txtSavedTime.Text = totalSavedTime.ToString(@"hh\:mm\:ss");

        }

        private void sessionTimer_Tick(object sender, EventArgs e)
        {
            txtSessionTime.Text = sessionStopwatch.Elapsed.ToString(@"hh\:mm\:ss");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
