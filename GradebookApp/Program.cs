using System;
using System.Collections.Generic;
using System.Linq;


namespace GradebookApp
{


    public class Gradebook
    {
        private readonly List<double> _grades = new();
        public void AddGrade(double grade)
        {
            if (grade < 0 || grade > 100)
                throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 0 and 100.");

            _grades.Add(grade);
        }

        public void AddGrade(IEnumerable<double> grades)
        {
            foreach (var grade in grades)
            {
                AddGrade(grade);
            }
        }

        public double GetAverage()
        {
            if (_grades.Count != 0)
            {
                return _grades.Average();
            } 
            else
            {
                return 0;
            }
        }

        public double GetHighest()
        {
            if (_grades.Count == 0)
                return 0;

            return _grades.Max();
        }

        public double GetLowest()
        {
            if (_grades.Count == 0)
                return 0;

            return _grades.Min();
        }

        public int GetCount()
        {
            return _grades.Count;
        }

        public void Clear()
        {
            _grades.Clear();
        }


        static void Main(string[] args)
        {
            Gradebook gradebook = new Gradebook();
            bool running = true;

            while (running)
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine(" GRADEBOOK APP");
                Console.WriteLine("-------------------------");
                Console.WriteLine("1. Add grade/grades");
                Console.WriteLine("2. View summary");
                Console.WriteLine("3. Clear all grades");
                Console.WriteLine("4. Exit");
                Console.WriteLine("-------------------------");

                Console.Write("Select an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        AddingGrades(gradebook);
                        break;

                    case "2":
                        ShowSummary(gradebook); 
                        break;

                    case "3":
                        gradebook.Clear();
                        Console.WriteLine("Gradebook cleared.");
                        break;
                    case "4":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;

                }
                Console.WriteLine("Press any key to continue.");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void AddingGrades(Gradebook gradebook)
        {
            Console.Write("How many grades would you like to enter? ");
            if (Int32.TryParse(Console.ReadLine(), out int qty))
            {
                if (qty > 0)
                {
                    if (qty == 1)
                    {
                        Console.Write("What is the grade you wish to enter? ");
                        if (Double.TryParse(Console.ReadLine(), out double grade))
                        {
                            if (grade >= 0 && grade <= 100)
                            {
                                gradebook.AddGrade(grade);
                            }
                            else
                            {
                                Console.WriteLine("Grade must be a number from 0 to 100.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("That is not a number.");
                        }
                    }
                    else if (qty > 1)
                    {
                        List<double> grades = new List<double>();

                        for (int i = 1; i <= qty; i++)
                        {
                            Console.WriteLine("Enter grade " + i);
                                if (Double.TryParse(Console.ReadLine(), out double grade))
                                {
                                    if (grade >= 0 && grade <= 100)
                                    {
                                        grades.Add(grade);
                                    }
                                    else
                                    {
                                        i--;
                                        Console.WriteLine("Grade must be a number from 0 to 100!");
                                    }
                                }
                                else
                                {
                                    i--;
                                    Console.WriteLine("This is not a number");
                                }
                            }
                            gradebook.AddGrade(grades);
                        }
                    }
                }
            
                else
                {
                    Console.WriteLine("Please enter a positive number.");
                }
            }
        static void ShowSummary(Gradebook gradebook)
        {
            if (gradebook.GetCount() == 0)
            {
                Console.WriteLine("No grades Entered yet.");
            }
            else
            {
                double averageGrade = gradebook.GetAverage();
                double highestGrade = gradebook.GetHighest();
                double lowestGrade = gradebook.GetLowest();
                Console.WriteLine("------Summary------");
                Console.WriteLine($"Average Grade: {averageGrade:F2}");
                Console.WriteLine($"Highest Grade: {highestGrade:F2}");
                Console.WriteLine($"Lowest Grade : {lowestGrade:F2}");
                Console.WriteLine("-------------------");
            }
        }
    }
}