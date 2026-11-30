using System;
using System.Collections;

namespace CSharp_Collections_HashTable
{
    class Program
    {
        static void Main()
        {
            Hashtable MyHash = new Hashtable();
            MyHash.Add("Car", "BMW");
            MyHash.Add("bike", "MIT");
            MyHash.Add(1, "Airoplain");
            MyHash.Add(10, "Helicopter");
            MyHash.Add("Nameletters", 10);


            Console.WriteLine($"the value is : {MyHash[1]}");
            Console.WriteLine($"the value is : {MyHash["bike"]}");
            Console.WriteLine($"the value is : {MyHash[10]}");
            Console.WriteLine($"the value is : {MyHash["Nameletters"]}");


            // looping the hashtable

            foreach(DictionaryEntry entry in MyHash)
            {
                Console.WriteLine(entry.Key+" : "+entry.Value);
            }

            // key checking in hashtable

            bool namechecking = MyHash.Contains("Car");
            Console.WriteLine($" the car is available : {namechecking}");

            Console.WriteLine("remove the record ---------------------------------------");

            // remove the record from hashtable

            MyHash.Remove("bike");
            foreach(DictionaryEntry entry in MyHash)
            {
                Console.WriteLine($"the Key { entry.Key} : {entry.Value}");
            }

            Console.WriteLine("updating value ---------------------------------------");

            // updating the salary data
            MyHash["Car"] = "Porsha";
            foreach (DictionaryEntry entry in MyHash)
            {
                Console.WriteLine($"the Key {entry.Key} : {entry.Value}");
            }

            // to clear all data in HashTable
            MyHash.Clear();
        }
    }
}
