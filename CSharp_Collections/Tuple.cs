using System;
using System.Collections.Generic;

namespace CSharp_Collections_Tuple
{
    class Program
    {
        static int getProductId()
        {
            return 101;
        }
        static string getProductName()
        {
            return "Himalaya";
        }
        static double getProductPrice()
        {
            return 258.89;
        }

        //Tuple
        static (int productId, string productName,double price) getProductDetails()
        {
            return (201, "sandoor", 249);
        }



        static void Main()
        {
            int product_id = getProductId();
            Console.WriteLine(product_id);
            string product_name = getProductName();
            Console.WriteLine(product_name);
            double price = getProductPrice();
            Console.WriteLine(price);


            //Tuple calling

            (int pdid, string pname,double pprice) = getProductDetails();

            Console.WriteLine($"productid : {pdid}, productname : {pname}, productprice :{pprice}");


            // value type tuple

            (int uid, string name, bool uActive) Uuser = (50, "Alien", true);


            Tuple<int, string, double> Workers = new Tuple<int, string, double>(50, "Sprrow", 349);

            Console.WriteLine($"worker id {Workers.Item1}, worker name : {Workers.Item2}, worker rate : {Workers.Item3}");

            var studentReport = (1003, "jain kerdsa", 900.90);
            Console.WriteLine($"studentId {studentReport.Item1}, studentName {studentReport.Item2}, studentneedtopay {studentReport.Item3}");


             var labberRecord = (id :1003,name: "jain kerdsa",Amound: 900.90);
            Console.WriteLine($"studentId {labberRecord.id}, studentName {labberRecord.name}, studentneedtopay {labberRecord.Amound}");
            Console.WriteLine(labberRecord.GetType());
        }
    }
}
