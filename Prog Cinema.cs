using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] seat = { "A1", "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "A10" };
            string[] seat2 = { "B1", "B2", "B3", "B4", "B5", "B6", "B7", "B8", "B9", "B10" };
            string[] seat3 = { "C1", "C2", "C3", "C4", "C5", "C6", "C7", "C8", "C9", "C10" };
            int menu = 0;
            int time = 0;
            bool validseat = false;
            bool bookmovie = false;
            bool pickseat = false;
            int movieselected = 0;
            string chosenseat = "";
            Console.WriteLine("============================");
            Console.WriteLine("       Vermillio CINEMA       ");
            Console.WriteLine("============================");

            Console.WriteLine("[1] Customer:");
            Console.WriteLine("[2] Exit: ");


            while (!bookmovie)
            {

                Console.Write("Enter Choice: ");
                menu = Convert.ToInt32(Console.ReadLine());
                switch (menu)
                {

                    case 1:
                        Console.WriteLine("==========================================================");
                        Console.WriteLine("[1] The Gorge");
                        Console.WriteLine("[2] Violet Evergarden The Movie");
                        Console.WriteLine("[3] A Silent Voice");
                        Console.WriteLine("[4] The Tunnel to Summer, the Exit of Goodbyes (2022)");
                        Console.WriteLine("==========================================================");
                        Console.Write("Choose a Movie: ");
                        movieselected = Convert.ToInt32(Console.ReadLine());
                        if (movieselected == 1)
                        {
                            Console.WriteLine("Showing Time for: [The Gorge] ");
                            Console.WriteLine("1. 8:00am - $100");
                            Console.WriteLine("2. 12:00pm - $9");
                            Console.WriteLine("3. 4:00pm - $7");
                            Console.WriteLine("Select a time: ");
                            time = Convert.ToInt32(Console.ReadLine());
                        }
                        else if (movieselected == 2)
                        {
                            Console.WriteLine("Showing Time: Violet Evergarden The Movie");
                            Console.WriteLine("1. 9:00am - $12");
                            Console.WriteLine("2. 11:00am - $12");
                        }
                        else if (movieselected == 3)
                        {
                            Console.WriteLine("Showing Time: A Silent Voice");
                            Console.WriteLine("1. 4:00am - $10");
                            Console.WriteLine("2. 6:00am - $9");
                            Console.WriteLine("3. 10:00am - $11");
                        }
                        else if (movieselected == 4)
                        {
                            Console.WriteLine("Showing Time: The Tunnel to Summer, the Exit of Goodbyes (2022)");
                            Console.WriteLine("1. 7:30am - $11");
                            Console.WriteLine("2. 9:00am - $12");
                            Console.WriteLine("3. 12:00pm - $15");
                        }
                        else if (movieselected >= 5)
                        {
                            Console.WriteLine("Enter valid Number");
                            break;
                        }
                        bookmovie = true;
                        pickseat = true;
                        break;
                    case 2:
                        Console.WriteLine("You have exited!");
                        return;
                    default:
                        Console.WriteLine("Invalid Number: ");
                        break;
                }

                if ()
                Console.WriteLine();
                while (pickseat)
                {
                    validseat = false; // reset before each new seat choice

                    Console.WriteLine("=======================Screen=====================");
                    Console.WriteLine();
                    for (int i = 0; i < 10; i++)
                        Console.Write("[" + seat[i] + "] ");
                    Console.WriteLine("\n");
                    for (int i = 0; i < 10; i++)
                        Console.Write("[" + seat2[i] + "] ");
                    Console.WriteLine("\n");
                    for (int i = 0; i < 10; i++)
                        Console.Write("[" + seat3[i] + "] ");
                    Console.WriteLine();
                    Console.WriteLine("====================================================");

                    Console.Write("Choose a seat: ");
                    chosenseat = Console.ReadLine();

                    // Check and replace seat
                    for (int i = 0; i < 10; i++)
                    {
                        if (chosenseat == seat[i])
                        {
                            seat[i] = "X";
                            validseat = true;
                            break;
                        }
                        else if (chosenseat == seat2[i])
                        {
                            seat2[i] = "X";
                            validseat = true;
                            break;
                        }
                        else if (chosenseat == seat3[i])
                        {
                            seat3[i] = "X";
                            validseat = true;
                            break;
                        }
                    }

                    if (!validseat)
                    {
                        Console.WriteLine("Enter a valid seat number.");
                        continue; // skip asking again if invalid
                    }
                    else
                    {
                        Console.WriteLine($"Seat {chosenseat} booked successfully!");
                    }

                    Console.Write("Will you choose another seat? (y/n): ");
                    string decide = Console.ReadLine().ToLower();

                    if (decide == "n")
                    {
                    
                        Console.WriteLine("\nFinal Seat Plan:");
                        Console.WriteLine("=======================Screen=====================");
                        for (int i = 0; i < 10; i++)
                            Console.Write("[" + seat[i] + "] ");
                        Console.WriteLine("\n");
                        for (int i = 0; i < 10; i++)
                            Console.Write("[" + seat2[i] + "] ");
                        Console.WriteLine("\n");
                        for (int i = 0; i < 10; i++)
                            Console.Write("[" + seat3[i] + "] ");
                        Console.WriteLine();
                        Console.WriteLine("====================================================");

                        pickseat = false; // exit loop
                    }
                }




            }

        }
    }
}