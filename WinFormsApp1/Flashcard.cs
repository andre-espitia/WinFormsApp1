using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    // This class represents a single flashcard 
    public class Flashcard
    {
        // The question shown to the user
        public string Question { get; set; }

        // The correct answer for the question
        public string Answer { get; set; }

        // Constructor - sets the question and answer
        public Flashcard(string question, string answer)
        {
            Question = question;
            Answer = answer;
        }

        // Checks if the user's answer matches the correct answer
        public virtual bool CheckAnswer(string userAnswer)
        {
            // Trim removes extra spaces, ToLower ignores capitalization
            return userAnswer.Trim().ToLower() == Answer.Trim().ToLower();
        }
    }
}