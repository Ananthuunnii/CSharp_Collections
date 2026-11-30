using System;
using System.Collections.Generic;

namespace CSharp_Collections_Dictionary
{
    class Program
    {
        static void Main()
        {
            Dictionary<int, string> onebook = new Dictionary<int, string>();

            onebook.Add(1, "Foodball");
            onebook.Add(2, "Cricket");
            onebook.Add(3, "Voliball");
            onebook.Add(4, "Basketball");

            Console.WriteLine("Dictionary values ---------------------------------------");
            foreach(var num in onebook)
            {
                Console.WriteLine(num.Key +" : "+ num.Value);
            }

            Console.WriteLine("values Fetching ---------------------------------------");
            // this way the value fetching using key
            foreach(int num in onebook.Keys)
            {
                Console.WriteLine(onebook[num]);
            }

            // Key checking

            bool keycheck = onebook.ContainsKey(10);
            Console.WriteLine($"the key is {keycheck}");


            Console.WriteLine("update the value ---------------------------------------");
            // update the value based on the key
            onebook[4] = "hokey";
            foreach (var num in onebook)
            {
                Console.WriteLine(num.Key + " : " + num.Value);
            }


            Console.WriteLine("remove the value using key ---------------------------------------");
            // remove the value using key
            onebook.Remove(3);
            foreach (var num in onebook)
            {
                Console.WriteLine(num.Key + " : " + num.Value);
            }

        }
    }
}
