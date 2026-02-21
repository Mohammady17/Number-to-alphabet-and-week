using System;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Welcome");
                Console.WriteLine("Enter a number to execute:");
                Console.WriteLine("1. Convert number to alphabet");
                Console.WriteLine("2. Convert number to day of week");
                Console.WriteLine("3. Exit");
                Console.Write("--> ");
                var userOpt = Convert.ToInt32(Console.ReadLine());

                    switch (userOpt)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("Enter a number between 1 to 10:");
                            Console.Write("--> ");
                            userOpt = Convert.ToInt32(Console.ReadLine());

                            switch (userOpt)
                            {
                                case 1:
                                    Console.WriteLine("--> Result: One");
                                    Console.ReadLine();
                                    break;
                                case 2:
                                    Console.WriteLine("--> Result: Two");
                                    Console.ReadLine();
                                    break;
                                case 3:
                                    Console.WriteLine("--> Result: Three");
                                    Console.ReadLine();
                                    break;
                                case 4:
                                    Console.WriteLine("--> Result: Four");
                                    Console.ReadLine();
                                    break;
                                case 5:
                                    Console.WriteLine("--> Result: Five");
                                    Console.ReadLine();
                                    break;
                                case 6:
                                    Console.WriteLine("--> Result: Six");
                                    Console.ReadLine();
                                    break;
                                case 7:
                                    Console.WriteLine("--> Result: Seven");
                                    Console.ReadLine();
                                    break;
                                case 8:
                                    Console.WriteLine("--> Result: Eight");
                                    Console.ReadLine();
                                    break;
                                case 9:
                                    Console.WriteLine("--> Result: Nine");
                                    Console.ReadLine();
                                    break;
                                case 10:
                                    Console.WriteLine("--> Result: Ten");
                                    Console.ReadLine();
                                    break;
                                default:
                                    Console.WriteLine("You entered a number out of range!");
                                    Console.Write("--> ");
                                    Console.ReadLine();
                                    break;
                            }
                            break;
                        case 2:
                            Console.Clear();
                            Console.WriteLine("Enter a number between 1 to 7 for days of the week");
                            Console.Write("--> ");
                            userOpt = Convert.ToInt32(Console.ReadLine());

                            switch (userOpt)
                            {
                                case 1:
                                    Console.WriteLine("--> Result: Saturday");
                                    Console.ReadLine();
                                    break;
                                case 2:
                                    Console.WriteLine("--> Result: Sunday");
                                    Console.ReadLine();
                                    break;
                                case 3:
                                    Console.WriteLine("--> Result: Monday");
                                    Console.ReadLine();
                                    break;
                                case 4:
                                    Console.WriteLine("--> Result: Tuesday");
                                    Console.ReadLine();
                                    break;
                                case 5:
                                    Console.WriteLine("--> Result: Wednesday");
                                    Console.ReadLine();
                                    break;
                                case 6:
                                    Console.WriteLine("--> Result: Thursday");
                                    Console.ReadLine();
                                    break;
                                case 7:
                                    Console.WriteLine("--> Result: Friday");
                                    Console.ReadLine();
                                    break;
                                default:
                                    Console.WriteLine("You entered a number out of range!");
                                    Console.Write("--> ");
                                    Console.ReadLine();
                                    break;
                            }
                            break;
                        case 3:
                            Console.WriteLine("Thank you. Good bye");
                            Environment.Exit(0);
                            break;
                        default:
                            Console.WriteLine("Entered wrong option! Try again");
                            Console.Write("-->");
                            Console.ReadLine();
                            break;
                    }
                
            } while (true) ; 
        }
    }
}