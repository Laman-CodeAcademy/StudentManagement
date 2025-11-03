using System;
using System.Xml.Linq;

namespace MyFirstApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome");
            Student[] students = new Student[0];
            int choice;
            do
            {
                Console.WriteLine("enter your choice");
                Console.WriteLine("1.Add new student");
                Console.WriteLine("2.Delete a student");
                Console.WriteLine("3,add grade");
                Console.WriteLine("4.show all the students");
                Console.WriteLine("5.exit");
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter name: ");
                        string name = Console.ReadLine();
                        Console.Write("Enter surname: ");
                        string surname = Console.ReadLine();

                        //telebenin grade arrayini yaratmaq, grade sayisina uygun
                        Console.Write("enter number of grades:");
                        int gradeCount = Convert.ToInt32(Console.ReadLine());
                        int[] grades = new int[gradeCount];

                        for (int i = 0; i < gradeCount; i++)
                        {
                            Console.Write($"Enter grade {i + 1}: ");
                            grades[i] = Convert.ToInt32(Console.ReadLine());
                        }

                        Student[] copy = new Student[students.Length + 1];
                        for (int i = 0; i < students.Length; i++)
                        {
                            copy[i] = students[i];
                        }

                        copy[copy.Length - 1] = new Student(name, surname, grades);
                        students = copy;

                        Console.WriteLine("Student added!\n");
                        break;
                    case 2:
                        Console.Write("Enter ID of the student to delete: ");
                        int deleteId = Convert.ToInt32(Console.ReadLine());

                        bool found = false; 
                        int deleteIndex = 0;

                        for (int i = 0; i < students.Length; i++)
                        {
                            if (students[i].Id == deleteId)
                            {
                                found = true;       
                                deleteIndex = i; // silinmeli olan telebenin indeksi
                                break;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("Student not found!\n");
                        }
                        else
                        {
                            // 1 vahid kiçik yeni array
                            Student[] newStudents = new Student[students.Length - 1];

                            int j = 0;
                            for (int i = 0; i < students.Length; i++)
                            {
                                if (i == deleteIndex)
                                {
                                    continue; // telebeleri yeni yaratdigimzi arraya elave edirik , silinecek indeksli telebeden basqa
                                }
                                newStudents[j] = students[i];
                                j++;
                            }

                            students = newStudents; 
                            Console.WriteLine("Student deleted successfully!\n");
                        }
                        break;

                    case 3:
                        Console.Write("Enter ID of the student to add a grade: ");
                        int idToAdd = Convert.ToInt32(Console.ReadLine());
                        bool foundStudent = false;

                        for (int i = 0; i < students.Length; i++)
                        {
                            if (students[i].Id == idToAdd)
                            {
                                foundStudent = true; // enter etdiyimiz id e uygun id'li telebeni tapiriq

                                // yeni grade
                                Console.Write("Enter new grade: ");
                                int newGrade = Convert.ToInt32(Console.ReadLine());

                                int[] oldGrades = students[i].Grades; //kohne grade arrayi
                                int[] updatedGrades = new int[oldGrades.Length + 1]; //yeni qiymetli , 1 vahid uzun arrayimiz

                                for (int j = 0; j < oldGrades.Length; j++)
                                {
                                    updatedGrades[j] = oldGrades[j]; //copy edirik
                                }

                                updatedGrades[updatedGrades.Length - 1] = newGrade;
                                students[i].Grades = updatedGrades;

                                Console.WriteLine("Grade added!\n");
                                break;
                            }
                        }

                        if (!foundStudent)
                        {
                            Console.WriteLine("Student not found!\n");
                        }
                        break ;


                    case 4:
                        Console.WriteLine("All students:\n");

                        if (students.Length == 0)
                        {
                            Console.WriteLine("There is no student.\n");
                        }
                        else
                        {
                            for (int i = 0; i < students.Length; i++)
                            {
                                students[i].ShowInfo();
                            }
                        }
                        break;

                    default:
                        break;
                }
            } while (choice!=5);
        }
    }

        public class Student
        {
            public int Id;
            public string Name;
            public string Surname;
            public int[] Grades;
            private static int count = 0;

            public Student( string name, string surname, int[] grades)
            {
                Id = count++;
                Name = name;
                Surname = surname;
                Grades = grades;
            }

            public static int GetAverage(int[] grades)
            {
                int total = 0;
                for (int i = 0; i < grades.Length; i++)
                {
                    total += grades[i];
                }
                int gpa = total / grades.Length;
                return gpa;
            }

            public void ShowInfo()
            {
                int gpa = GetAverage(Grades);
                Console.WriteLine($"{Id}.name:{Name} surname:{Surname} gpa:{gpa}\n");
    
            }

        }
    }

