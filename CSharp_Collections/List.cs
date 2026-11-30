using System;
using System.Collections.Generic;

namespace CSharp_Collections_List
{
    class Program
    {
        static void Main()
        {
            List<int> Num_basket = new List<int>();

            Num_basket.Add(13);
            Num_basket.Add(46);
            Num_basket.Add(2);
            Num_basket.Add(82);
            Num_basket.Add(38);
            Num_basket.Add(75);

            //find the count of the list
            Console.WriteLine($"Conunt of the list :{Num_basket.Count}");

            // printing the list numbers
            foreach(int num in Num_basket)
            {
                Console.WriteLine($"List data :{num}");
            }


            //Remove the value from list
            Num_basket.Remove(38);
            Console.WriteLine($"Conunt of the list :{Num_basket.Count}");


            // String i list

            List<string> Str_list = new List<String>() { "Bob", "Alies", "Wonder" };
            Console.WriteLine($"Conunt of the list Before :{Str_list.Count}");
            Str_list.Remove("Wonder");
            Console.WriteLine($"Conunt of the list After :{Str_list.Count}");


            Console.WriteLine($"Value Adding ---------------------------------------------");
            // add value in specific index
            List<int> scores = new List<int> { 10, 20, 25, 30, 35, 40 };
            scores.Insert(1, 15);
            foreach(int num in scores)
            {
                Console.WriteLine(num);
            }

            Console.WriteLine($"Value remove speacific position ---------------------------");
            // remove a specific position value

            scores.RemoveAt(2);
            Console.WriteLine($" after removing");
            foreach (int num in scores)
            {
                Console.WriteLine(num);
            }

            //updating the value in list
            scores[2] = 20;
            Console.WriteLine($" after updating value");
            foreach (int num in scores)
            {
                Console.WriteLine(num);
            }

            // value existance checking

            bool valuecheck = scores.Contains(25);
            Console.WriteLine($"the existance is : {valuecheck}");

        }
    }
}
