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

            txtSessionTime.Text = "00:00:00";

            LoadSavedTime();
        }

        private void LoadSavedTime()
        {
            if (File.Exists(filePath))
            {
                string[] savedTimes = File.ReadAllLines(filePath);
                totalSavedTime = TimeSpan.Zero;

                foreach (string timeStr in savedTimes)
                {
                    if (TimeSpan.TryParse(timeStr, out TimeSpan savedTime))
                    {
                        totalSavedTime = totalSavedTime.Add(savedTime);
                    }
                }

                txtSavedTime.Text = totalSavedTime.ToString(@"hh\:mm\:ss");     // Update the TextBox with the total saved time
            }
            else
            {
                txtSavedTime.Text = "00:00:00";     // If the file doesn't exist, clear the TextBox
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
            
            TimeSpan currentSessionTime = sessionStopwatch.Elapsed;         // Add the current session time to the total saved time
            totalSavedTime = totalSavedTime.Add(currentSessionTime);

            
            File.AppendAllText(filePath, currentSessionTime.ToString(@"hh\:mm\:ss") + Environment.NewLine);     // Append the current session time to the file

            sessionStopwatch.Reset();                                       // Reset the stopwatch for the next session
            txtSessionTime.Text = "00:00:00";

            txtSavedTime.Text = totalSavedTime.ToString(@"hh\:mm\:ss");     // Update the saved time TextBox with the new total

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
