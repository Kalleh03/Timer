namespace Timer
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
            txtSessionTime = new TextBox();
            btnStart = new Button();
            btnStop = new Button();
            btnSave = new Button();
            sessionTimer = new System.Windows.Forms.Timer(components);
            txtSavedTime = new TextBox();
            SuspendLayout();
            // 
            // txtSessionTime
            // 
            txtSessionTime.Location = new Point(33, 30);
            txtSessionTime.Name = "txtSessionTime";
            txtSessionTime.ReadOnly = true;
            txtSessionTime.Size = new Size(100, 23);
            txtSessionTime.TabIndex = 0;
            txtSessionTime.TextChanged += txtSessionTime_TextChanged;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(186, 30);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(186, 59);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 2;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click_1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(186, 88);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click_2;
            // 
            // sessionTimer
            // 
            sessionTimer.Interval = 1000;
            sessionTimer.Tick += sessionTimer_Tick;
            // 
            // txtSavedTime
            // 
            txtSavedTime.Location = new Point(33, 60);
            txtSavedTime.Name = "txtSavedTime";
            txtSavedTime.ReadOnly = true;
            txtSavedTime.Size = new Size(100, 23);
            txtSavedTime.TabIndex = 4;
            txtSavedTime.TextChanged += textBox1_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(471, 474);
            Controls.Add(txtSavedTime);
            Controls.Add(btnSave);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(txtSessionTime);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSessionTime;
        private Button btnStart;
        private Button btnStop;
        private Button btnSave;
        private System.Windows.Forms.Timer sessionTimer;
        private TextBox txtSavedTime;
    }
}
