using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    // Inherits from Flashcard
    public class MultipleChoiceFlashcard : Flashcard
    {
        public string[] Choices { get; set; }

        public MultipleChoiceFlashcard(string question, string answer, string[] choices)
            : base(question, answer)
        {
            Choices = choices;
        }
    }
}
