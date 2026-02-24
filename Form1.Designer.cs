namespace StopwatchApp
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
            btnStart = new Button();
            btnEnd = new Button();
            btnExit = new Button();
            lblStartTime = new Label();
            lblEndTime = new Label();
            lblElapsed = new Label();
            lblBlank1 = new Label();
            lblBlank2 = new Label();
            label6 = new Label();
            lblBlank3 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(31, 36);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 34);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // btnEnd
            // 
            btnEnd.Location = new Point(31, 141);
            btnEnd.Name = "btnEnd";
            btnEnd.Size = new Size(112, 34);
            btnEnd.TabIndex = 1;
            btnEnd.Text = "End";
            btnEnd.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(31, 229);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 34);
            btnExit.TabIndex = 2;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Location = new Point(311, 41);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(91, 25);
            lblStartTime.TabIndex = 3;
            lblStartTime.Text = "Start Time";
            // 
            // lblEndTime
            // 
            lblEndTime.AutoSize = true;
            lblEndTime.Location = new Point(311, 150);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(85, 25);
            lblEndTime.TabIndex = 4;
            lblEndTime.Text = "End Time";
            // 
            // lblElapsed
            // 
            lblElapsed.AutoSize = true;
            lblElapsed.Location = new Point(311, 238);
            lblElapsed.Name = "lblElapsed";
            lblElapsed.Size = new Size(116, 25);
            lblElapsed.TabIndex = 5;
            lblElapsed.Text = "Elapsed Time";
            // 
            // lblBlank1
            // 
            lblBlank1.AutoSize = true;
            lblBlank1.BorderStyle = BorderStyle.Fixed3D;
            lblBlank1.Location = new Point(583, 45);
            lblBlank1.Name = "lblBlank1";
            lblBlank1.Size = new Size(2, 27);
            lblBlank1.TabIndex = 6;
            // 
            // lblBlank2
            // 
            lblBlank2.AutoSize = true;
            lblBlank2.BorderStyle = BorderStyle.Fixed3D;
            lblBlank2.Location = new Point(583, 146);
            lblBlank2.Name = "lblBlank2";
            lblBlank2.Size = new Size(2, 27);
            lblBlank2.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(542, 238);
            label6.Name = "label6";
            label6.Size = new Size(0, 25);
            label6.TabIndex = 8;
            // 
            // lblBlank3
            // 
            lblBlank3.AutoSize = true;
            lblBlank3.BorderStyle = BorderStyle.Fixed3D;
            lblBlank3.Location = new Point(583, 238);
            lblBlank3.Name = "lblBlank3";
            lblBlank3.Size = new Size(2, 27);
            lblBlank3.TabIndex = 9;
            // 
            // timer1
            // 
            timer1.Tick += Timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblBlank3);
            Controls.Add(label6);
            Controls.Add(lblBlank2);
            Controls.Add(lblBlank1);
            Controls.Add(lblElapsed);
            Controls.Add(lblEndTime);
            Controls.Add(lblStartTime);
            Controls.Add(btnExit);
            Controls.Add(btnEnd);
            Controls.Add(btnStart);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Button btnEnd;
        private Button btnExit;
        private Label lblStartTime;
        private Label lblEndTime;
        private Label lblElapsed;
        private Label lblBlank1;
        private Label lblBlank2;
        private Label label6;
        private Label lblBlank3;
        private System.Windows.Forms.Timer timer1;
    }
}
