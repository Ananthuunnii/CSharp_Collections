using System;
using System.Collections.Generic;

namespace CSharp_Collections_HashSet
{
    class Program
    {
        static void Main()
        {
            HashSet<String> UserName = new HashSet<string>();
            UserName.Add("Bappu");
            UserName.Add("Chinna");
            UserName.Add("Ahamadh");
            UserName.Add("Sheeru");

            foreach(string item in UserName)
            {
                Console.WriteLine($" the items : { item}");
            }


            UserName.Add("Chinna");  // duplicate value we can add like this but
                                     // it's restrict the duplicate values

            // value contain check
            bool checkname = UserName.Contains("Sheeru");
            Console.WriteLine($"the checked username exist : {checkname}");

            // remove a value from hashset

            UserName.Remove("Bappu");
            foreach (string item in UserName)
            {
                Console.WriteLine($" the items : {item}");
            }



        }
    }
}
