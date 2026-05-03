namespace PracticaEvaluable2
{
    partial class MainForm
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
            listBoxStudents = new ListBox();
            label1 = new Label();
            label2 = new Label();
            listBoxAdmins = new ListBox();
            buttonExit = new Button();
            btnVoicecommand = new Button();
            textvoz = new TextBox();
            btnstop = new Button();
            SuspendLayout();
            // 
            // listBoxStudents
            // 
            listBoxStudents.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxStudents.FormattingEnabled = true;
            listBoxStudents.ItemHeight = 17;
            listBoxStudents.Location = new Point(14, 59);
            listBoxStudents.Margin = new Padding(3, 4, 3, 4);
            listBoxStudents.Name = "listBoxStudents";
            listBoxStudents.SelectionMode = SelectionMode.None;
            listBoxStudents.Size = new Size(725, 174);
            listBoxStudents.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 35);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 1;
            label1.Text = "Students";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 248);
            label2.Name = "label2";
            label2.Size = new Size(59, 20);
            label2.TabIndex = 2;
            label2.Text = "Admins";
            // 
            // listBoxAdmins
            // 
            listBoxAdmins.Font = new Font("Courier New", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxAdmins.FormattingEnabled = true;
            listBoxAdmins.ItemHeight = 17;
            listBoxAdmins.Location = new Point(14, 272);
            listBoxAdmins.Margin = new Padding(3, 4, 3, 4);
            listBoxAdmins.Name = "listBoxAdmins";
            listBoxAdmins.SelectionMode = SelectionMode.None;
            listBoxAdmins.Size = new Size(725, 123);
            listBoxAdmins.TabIndex = 3;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(654, 407);
            buttonExit.Margin = new Padding(3, 4, 3, 4);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(86, 31);
            buttonExit.TabIndex = 4;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // btnVoicecommand
            // 
            btnVoicecommand.Location = new Point(14, 407);
            btnVoicecommand.Name = "btnVoicecommand";
            btnVoicecommand.Size = new Size(163, 29);
            btnVoicecommand.TabIndex = 5;
            btnVoicecommand.Text = "Voice command";
            btnVoicecommand.UseVisualStyleBackColor = true;
            btnVoicecommand.Click += btnVoicecommand_Click;
            // 
            // textvoz
            // 
            textvoz.Location = new Point(183, 408);
            textvoz.Name = "textvoz";
            textvoz.Size = new Size(338, 27);
            textvoz.TabIndex = 6;
            // 
            // btnstop
            // 
            btnstop.Location = new Point(527, 408);
            btnstop.Name = "btnstop";
            btnstop.Size = new Size(121, 29);
            btnstop.TabIndex = 7;
            btnstop.Text = "Stop";
            btnstop.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 448);
            Controls.Add(btnstop);
            Controls.Add(textvoz);
            Controls.Add(btnVoicecommand);
            Controls.Add(buttonExit);
            Controls.Add(listBoxAdmins);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(listBoxStudents);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Application with Usability, Accessibility, Polymorphism, and Inheritance";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxStudents;
        private Label label1;
        private Label label2;
        private ListBox listBoxAdmins;
        private Button buttonExit;
        private Button btnVoicecommand;
        private TextBox textvoz;
        private Button btnstop;
    }
}
