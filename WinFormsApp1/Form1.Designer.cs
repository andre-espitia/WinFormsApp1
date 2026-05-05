namespace WinFormsApp1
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
            lblQuestion = new Label();
            txtAnswer = new TextBox();
            btnSubmit = new Button();
            btnNext = new Button();
            lblFeedback = new Label();
            lblScore = new Label();
            rb1 = new RadioButton();
            rb2 = new RadioButton();
            rb3 = new RadioButton();
            rb4 = new RadioButton();
            SuspendLayout();
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(278, 55);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(134, 15);
            lblQuestion.TabIndex = 0;
            lblQuestion.Text = "Question will apear hear";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(278, 168);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(134, 23);
            txtAnswer.TabIndex = 1;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(254, 238);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(75, 23);
            btnSubmit.TabIndex = 2;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(377, 238);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 23);
            btnNext.TabIndex = 3;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // lblFeedback
            // 
            lblFeedback.AutoSize = true;
            lblFeedback.Location = new Point(336, 91);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(13, 15);
            lblFeedback.TabIndex = 4;
            lblFeedback.Text = "''";
            lblFeedback.Click += lblFeedback_Click;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(729, 9);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(48, 15);
            lblScore.TabIndex = 5;
            lblScore.Text = "Score: 0";
            // 
            // rb1
            // 
            rb1.AutoSize = true;
            rb1.Location = new Point(254, 124);
            rb1.Name = "rb1";
            rb1.Size = new Size(35, 19);
            rb1.TabIndex = 6;
            rb1.TabStop = true;
            rb1.Text = "a)";
            rb1.UseVisualStyleBackColor = true;
            rb1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // rb2
            // 
            rb2.AutoSize = true;
            rb2.Location = new Point(253, 149);
            rb2.Name = "rb2";
            rb2.Size = new Size(36, 19);
            rb2.TabIndex = 7;
            rb2.TabStop = true;
            rb2.Text = "b)";
            rb2.UseVisualStyleBackColor = true;
            rb2.CheckedChanged += rb2_CheckedChanged;
            // 
            // rb3
            // 
            rb3.AutoSize = true;
            rb3.Location = new Point(254, 174);
            rb3.Name = "rb3";
            rb3.Size = new Size(35, 19);
            rb3.TabIndex = 8;
            rb3.TabStop = true;
            rb3.Text = "c)";
            rb3.UseVisualStyleBackColor = true;
            // 
            // rb4
            // 
            rb4.AutoSize = true;
            rb4.Location = new Point(254, 199);
            rb4.Name = "rb4";
            rb4.Size = new Size(36, 19);
            rb4.TabIndex = 9;
            rb4.TabStop = true;
            rb4.Text = "d)";
            rb4.UseVisualStyleBackColor = true;
            rb4.CheckedChanged += radioButton4_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rb4);
            Controls.Add(rb3);
            Controls.Add(rb2);
            Controls.Add(rb1);
            Controls.Add(lblScore);
            Controls.Add(lblFeedback);
            Controls.Add(btnNext);
            Controls.Add(btnSubmit);
            Controls.Add(txtAnswer);
            Controls.Add(lblQuestion);
            Name = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblQuestion;
        private Button btnSubmit;
        private Button btnNext;
        private Label lblFeedback;
        private Label lblScore;
        private TextBox txtAnswer;
        private RadioButton rb1;
        private RadioButton rb2;
        private RadioButton rb3;
        private RadioButton rb4;
    }
}
