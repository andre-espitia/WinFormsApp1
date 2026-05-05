using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    // This is the main form that controls the UI and user interaction
    public partial class Form1 : Form
    {
        private Quiz quiz;                 // Handles questions and score
        private bool answered;             // Tracks if current question was answered
        private int questionsAttempted;    // Tracks how many questions the user has answered

        public Form1()
        {
            InitializeComponent();

            quiz = new Quiz();

            // Flashcard fill in the blank
            quiz.Cards.Add(new Flashcard("What is 1 + 1?", "2"));
            quiz.Cards.Add(new Flashcard("What is the capital of Colorado?", "Denver"));
            quiz.Cards.Add(new Flashcard("What programming language are we using?", "C#"));
            quiz.Cards.Add(new Flashcard("What keyword creates a class in C#?", "class"));
            quiz.Cards.Add(new Flashcard("How many states are there in the USA?", "50"));


            //Flashcard multiple choice
            quiz.Cards.Add(new MultipleChoiceFlashcard("What is 2 * 4?", "8", new string[] { "8", "3", "6", "5" }));
            quiz.Cards.Add(new MultipleChoiceFlashcard("Who is Luke Skywalkers Father?", "Anakin", new string[] { "Obi Wan", "Jar Jar", "Lebron James", "Anakin" }));
            quiz.Cards.Add(new MultipleChoiceFlashcard("When was uccs founded?", "1965", new string[] { "1958", "1965", "1981", "2026" }));
            quiz.Cards.Add(new MultipleChoiceFlashcard("What does OOP stand for?","Object Oriented Programming",
                new string[]
                {
                 "Only One Program",
                 "Object Option Process",
                 "Object Oriented Programming",
                 "Open Output Program"
                }));

            // Shuffle the questions so they appear in random order
            quiz.ShuffleQuestions();

            answered = false;
            questionsAttempted = 0;

            // Load the first question when the app starts
            LoadQuestion();
        }

        // Loads the current question onto the screen
        private void LoadQuestion()
        {
            if (!quiz.IsFinished())
            {
                Flashcard card = quiz.GetCurrentCard();

                lblQuestion.Text = card.Question;
                txtAnswer.Text = "";
                lblFeedback.Text = "";
                lblFeedback.ForeColor = System.Drawing.Color.Black;
                answered = false;

                // Clear radio button selections
                rb1.Checked = false;
                rb2.Checked = false;
                rb3.Checked = false;
                rb4.Checked = false;

                // If this question is multiple choice, show radio buttons
                if (card is MultipleChoiceFlashcard mc)
                {
                    txtAnswer.Visible = false;

                    rb1.Visible = true;
                    rb2.Visible = true;
                    rb3.Visible = true;
                    rb4.Visible = true;

                    rb1.Text = mc.Choices[0];
                    rb2.Text = mc.Choices[1];
                    rb3.Text = mc.Choices[2];
                    rb4.Text = mc.Choices[3];
                }
                else
                {
                    // If this question is fill in the blank, show text box
                    txtAnswer.Visible = true;

                    rb1.Visible = false;
                    rb2.Visible = false;
                    rb3.Visible = false;
                    rb4.Visible = false;
                }
            }
            else
            {
                // End of quiz
                lblQuestion.Text = "Quiz Finished!";
                txtAnswer.Enabled = false;
                btnSubmit.Enabled = false;
                btnNext.Enabled = false;

                rb1.Visible = false;
                rb2.Visible = false;
                rb3.Visible = false;
                rb4.Visible = false;

                double percentage = ((double)quiz.Score / quiz.Cards.Count) * 100;

                lblFeedback.Text = "Final Score: " + quiz.Score + "/" + quiz.Cards.Count +
                                   " (" + percentage.ToString("0") + "%)";
                lblFeedback.ForeColor = System.Drawing.Color.Black;
            }

            // Update score display
            lblScore.Text = "Score: " + quiz.Score + "/" + questionsAttempted;
        }

        // Runs when the user clicks Submit
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Prevent multiple submissions
            if (quiz.IsFinished() || answered)
            {
                return;
            }

            Flashcard currentCard = quiz.GetCurrentCard();

            // Start with textbox answer for fill-in questions
            string userAnswer = txtAnswer.Text;

            // If current question is multiple choice, use selected radio button
            if (currentCard is MultipleChoiceFlashcard)
            {
                if (rb1.Checked)
                {
                    userAnswer = rb1.Text;
                }
                else if (rb2.Checked)
                {
                    userAnswer = rb2.Text;
                }
                else if (rb3.Checked)
                {
                    userAnswer = rb3.Text;
                }
                else if (rb4.Checked)
                {
                    userAnswer = rb4.Text;
                }
                else
                {
                    lblFeedback.Text = "Please select an answer first.";
                    lblFeedback.ForeColor = System.Drawing.Color.Black;
                    return;
                }
            }

            // Check if answer is correct
            if (currentCard.CheckAnswer(userAnswer))
            {
                lblFeedback.Text = "Correct!";
                lblFeedback.ForeColor = System.Drawing.Color.Green;
                quiz.Score++;
            }
            else
            {
                lblFeedback.Text = "IncorrectS!\nCorrect answer: " + currentCard.Answer;
                lblFeedback.ForeColor = System.Drawing.Color.Red;
            }

            questionsAttempted++;
            answered = true;

            // Update score after answering
            lblScore.Text = "Score: " + quiz.Score + "/" + questionsAttempted;
        }

        // Runs when the user clicks Next
        private void btnNext_Click(object sender, EventArgs e)
        {
            // Forces user to answer before moving on
            if (!answered)
            {
                lblFeedback.Text = "Please submit an answer first.";
                lblFeedback.ForeColor = System.Drawing.Color.Black;
                return;
            }

            quiz.MoveNext();
            LoadQuestion();
        }

        private void lblFeedback_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rb2_CheckedChanged(object sender, EventArgs e)
        {
            
        }
    }
}