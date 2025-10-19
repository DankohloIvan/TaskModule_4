using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1

            //string userData;
            //Console.WriteLine("Enter number: ");
            //userData = Console.ReadLine();
            //int number = int.Parse(userData);
            //try
            //{
            //    Console.WriteLine(number);
            //}
            //catch (OverflowException ex)
            //{
            //    Console.WriteLine("Error: Owerflow int 32 bit");
            //}

            // 2

            //string binaryData;
            //Console.WriteLine("Enter binary number: ");
            //binaryData = Console.ReadLine();
            //int count = 0;
            //for (int i = 0; i < binaryData.Length; i++)
            //{
            //    int bit = binaryData[i] - '0';
            //    int level = (int)(Math.Pow(2, Math.Abs(i - binaryData.Length + 1)));
            //    count += level * bit;
            //}
            //Console.WriteLine(count);

            // 3

            CreditCard creditCard = new CreditCard("Ivan", "Ivanov", "Ivanovich", "20:45");

            // 4

            string example = Console.ReadLine();
            string[] numbers = example.Split('*');
            int product = 1;

            try
            {
                for (int i = 0; i < numbers.Length; i++)
                {
                    int number = int.Parse(numbers[i]);
                    product *= number;
                }
                Console.WriteLine(product);
            }
            catch {
                Console.WriteLine("Error: can be numbers not strings");
            }
        }
    }

    class CreditCard
    {
        private string _firstName;
        private string _lastName;
        private string _patronymic;
        private string _endDate;

        public CreditCard(string firstName, string lastName, string patronymic, string endDate)
        {
            _firstName = firstName;
            _lastName = lastName;
            _patronymic = patronymic;
            _endDate = endDate;
        }


    }
}
