using System;
using System.Text;
using System.Transactions;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Console.WriteLine("Enter Number");
            //int Number = int.Parse(Console.ReadLine());
            //for (int i=1; i<=Number; i++)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Q2
            //Console.WriteLine("Enter Number");
            //int Number = int.Parse(Console.ReadLine());
            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.WriteLine($"{Number} * {i} ={Number * i}");
            //}

            #endregion

            #region Q3

            //int Number;
            //bool isValid;
            //do
            //{
            //    Console.WriteLine("Enter Nuumber");
            //    isValid = int.TryParse(Console.ReadLine(), out Number);
            //}
            //while (!isValid);
            //for (int i = 1; i<= Number; i++)
            //{
            //    if(i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion


            #region Q4
            //Console.WriteLine("Enter tow Number");
            //String input = Console.ReadLine();
            //String[] Number = input.Split(' ');
            //double Base = double.Parse(Number[0]);
            //double Exponent = double.Parse(Number[1]);
            //double result = Math.Pow(Base, Exponent);
            //Console.WriteLine($"{Base} power {Exponent} = {result}");

            #endregion
            #region Q5

            //Console.WriteLine("enter 5 subjects degrees");

            //            string Input = Console.ReadLine();
            //string[] StringInputs = Input.Split(' ');

            //double TotalMarks = 0, AvgMarks =0, percentage = 0;

            //            foreach (string mark in StringInputs) {

            //                TotalMarks += double.Parse(mark);
            //            }
            //AvgMarks =TotalMarks / 5;


            //percentage = (TotalMarks / 500) + 100;

            //            Console.WriteLine($"total marks {TotalMarks} / 500");

            //            Console.WriteLine($"avg marks = {AvgMarks}");

            //Console.WriteLine($"percentage {percentage}");


            #endregion
            #region Q6
            //Console.WriteLine("enter string");

            //string Input= Console.ReadLine();

            //char[] InputChars = Input.ToCharArray();

            //int LeftPointer = 0;

            //int RightPointer = InputChars.Length - 1;

            //while (LeftPointer < RightPointer)
            //{
            //    char temp = InputChars[LeftPointer];

            //    InputChars[LeftPointer] = InputChars[RightPointer];

            //    InputChars[RightPointer] = temp;

            //    LeftPointer++;

            //    RightPointer--;
            //}
            //Console.WriteLine("the reversed string => " + new string(InputChars));

            #endregion
            #region Q7
            //Console.WriteLine("enter input");
            //string Input = Console.ReadLine();

            //StringBuilder ReversedWord = new StringBuilder();


            // for (int i = Input.Length - 1; i >= 0; i--) {

            //    ReversedWord.Append(Input[i]);
            //}
            //Console.WriteLine($"reversed {ReversedWord}");
            #endregion


            #region Q8
            //Console.WriteLine("start");

            //int start = int.Parse(Console.ReadLine());

            //Console.WriteLine("end");

            //int end = int.Parse(Console.ReadLine());

            //Console.WriteLine("the primes ");

            //bool FoundPrimes = false;

            //for (int num = start; num <= end; num++)
            //{
            //    bool isPrime = true;

            //        if (num <= 1) isPrime = false;
            //        else
            //        {
            //            for (int i = 2; i <= Math.Sqrt(num); i++)
            //            {

            //                if (num % i == 0)
            //                {

            //                    isPrime = false;

            //                    break;

            //                }
            //            }
            //        }

            //        if (isPrime)
            //        {

            //            Console.Write(num + " ");
            //            FoundPrimes = true;

            //        }
            //    }

            //    if (!FoundPrimes) Console.WriteLine("No Primes");
            //    Console.WriteLine();

            #endregion

            #region Q9

            //Console.WriteLine("decimal number");

            //int DecimalNumber = int.Parse(Console.ReadLine());

            //StringBuilder BinaryNumber = new StringBuilder();

            //while (DecimalNumber > 0)
            //{
            //    int remainder = DecimalNumber % 2;

            //    BinaryNumber.Insert(0, remainder);

            //    DecimalNumber /= 2;
            //}
            //    Console.WriteLine($"the Binary is {BinaryNumber}");
            #endregion

        }
    }

    }

