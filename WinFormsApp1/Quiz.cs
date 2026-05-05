using System;
using System.Collections.Generic;

namespace WinFormsApp1
{
    // Quiz manager 
    public class Quiz
    {
        // List of all flashcards
        public List<Flashcard> Cards { get; set; }

        // Tracks which question the user is currently on
        public int CurrentIndex { get; set; }

        // Tracks how many correct answers the user has
        public int Score { get; set; }

        // Constructor - sets up the quiz with default values
        public Quiz()
        {
            Cards = new List<Flashcard>();
            CurrentIndex = 0;
            Score = 0;
        }

        // Returns the current flashcard being displayed
        public Flashcard GetCurrentCard()
        {
            return Cards[CurrentIndex];
        }

        // Moves to the next question in the list
        public void MoveNext()
        {
            CurrentIndex++;
        }

        // Checks if the quiz is finished
        public bool IsFinished()
        {
            return CurrentIndex >= Cards.Count;
        }

        // Randomizes the order of the questions
        public void ShuffleQuestions()
        {
            Random random = new Random();

            for (int i = Cards.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                // Swap positions of two questions
                Flashcard temp = Cards[i];
                Cards[i] = Cards[j];
                Cards[j] = temp;
            }
        }
    }
}