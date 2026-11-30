using System;
namespace CSharp_Array_Collections
{
    class Program
    {
        static void Main()
        {
            // array is a collection of values in same data type
            // array shoudld be fixed size

            int[] box = new int[5];
            int[] smallbox = new int[6] { 10,2,30,45,5,6 };
            int[] bigbox = new int[5] { 1,2,3,4,5};


            box[0] = 1;
            box[1] = 20;
            box[2] = 14;
            box[3] = 9;
            box[4] = 13;
            

            // Array data printing
            foreach(int i in smallbox)
            {
                Console.WriteLine($"number:{i}");
            }
            foreach (int i in bigbox)
            {
                Console.WriteLine($"given number:{i}");
            }


            // index finding
            int index1 = Array.IndexOf(box, 4);
            Console.WriteLine($" the answer is  :{index1}");

            int index2 = Array.IndexOf(box, 13);
            Console.WriteLine($" the answer is  :{index2}");

            //Array sorting
            Console.WriteLine($"Before Sorting");
            foreach (int i in box)
            {
                Console.WriteLine($"number:{i}");
            }
            Array.Sort(box);
            Console.WriteLine($"After Sorting");
            foreach (int i in box)
            {
                Console.WriteLine($"number:{i}");
            }

            //Array copying

            int[] dest_array = new int[box.Length];
            Array.Copy(box,dest_array,box.Length);
            foreach (int i in dest_array)
            {
                Console.WriteLine($"Dest_array number:{i}");
            }

        }
    }
}
