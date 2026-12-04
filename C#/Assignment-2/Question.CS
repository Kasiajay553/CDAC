using System;
using System.Collections.Generic;

namespace QuizApp
{
    public class Question
    {
        public string QuestionText { get; set; }
        public List<string> Options { get; set; }
        public int CorrectOptionIndex { get; set; } 
        public Question(string questionText, List<string> options, int correctOptionIndex)
        {
            QuestionText = questionText;
            Options = options;
            CorrectOptionIndex = correctOptionIndex;
        }

        public void DisplayQuestion()
        {
            Console.WriteLine($"\nQ: {QuestionText}");
            for (int i = 0; i < Options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
        }

        public bool CheckAnswer(int userChoice) 
        {
            return (userChoice - 1) == CorrectOptionIndex;
        }
    }

    class Program
    {
        static void Main()
        {
            Question q1 = new Question(
                "Which keyword is used to inherit a class in C#?",
                new List<string> { "extends", "inherits", ":", "implements" },
                2 
            );

            q1.DisplayQuestion();
            Console.Write("Enter your choice (1-4): ");
            if (int.TryParse(Console.ReadLine(), out int choice))// used check  covert the int int type and if false then it will asign with the 0
            {
                Console.WriteLine(q1.CheckAnswer(choice) ? "Correct!" : "Incorrect!");
            }
        }
    }
}
