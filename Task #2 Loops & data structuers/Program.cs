using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Security.Cryptography;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task__2_Loops___data_structuers
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q.1
            ////1 - Multiplication Table: Ask the user to enter a number and print its multiplication table
            ////from 1 to 12. "Enter a number to print its multiplication table: "

            //Console.WriteLine("Enter a number to print its multiplication table: ");
            // //num = 3
            //int num = Convert.ToInt32(Console.ReadLine());

            //for(int i = 1;i <= 12 ;i++)
            //{
            //    Console.WriteLine($"{num} * {i} = {num * i}");
            //}
            #endregion

            #region Q.2
            //// 2 - Summing First N Numbers: Ask the user to enter a number n, then calculate and
            ////print the sum of the first n natural numbers(1 + 2 + 3 + ... +n).

            //// n = 5 , sum=(1+2+3+4+5)

            //Console.WriteLine("Enter a number: ");

            //int n = Convert.ToInt32(Console.ReadLine());

            //int sum = 0;
            //for (int i = 1; i <= n; i++)
            //{
            //    sum += i;
            //}
            //Console.WriteLine($"the sum is :{sum}");

            #endregion


            #region Q.3
            //3 - Count Even and Odd Numbers(N Inputs) Ask the user how many numbers they
            //want to enter, then: Take those numbers one by one Count how many are even and
            //how many are odd.

            //int num;
            //int odd = 0, even =0;


            //Console.WriteLine("How many numbers you want to enter: ");
            //int numbers = Convert.ToInt32(Console.ReadLine());

            //List<int> ints = new List<int>();
            //for (int i = 1; i <= numbers; i++)
            //{
            //    Console.WriteLine($"Enter number {i}:");
            //    num = Convert.ToInt32(Console.ReadLine());
            //    ints.Add(num);

            //}

            //for (int i = 0; i < ints.Count; i++)
            //{
            //    if (ints[i] % 2 == 0)
            //        even++;
            //    else 
            //        odd++;
            //}


            //Console.WriteLine($"even = {even}\nodd = {odd}");



            #endregion

            #region Q.4
            // 4 - Number Filter with Break and Continue Ask the user to enter 10 numbers one by
            //one, but: Skip(ignore) negative numbers using continue >> "Negative numbers are
            //skipped." Stop the input early if the user enters 999 using break >> "Stop signal
            //received.Ending input early." In the end, print the sum of the valid (non-negative and
            //not 999) >> numbers entered "Sum of valid numbers: "
            //int init;
            //int sum = 0;

            //for (int i = 1; i < 11; i++)
            //{
            //    Console.WriteLine($"Enter number {i} :");
            //    init = int.Parse( Console.ReadLine() );

            //    if (init < 0)
            //        continue;
            //    else if (init == 999)
            //        break;

            //    sum += init;
            //}

            //Console.WriteLine($"sum = {sum}");
            #endregion

            #region Bonus


            //   -Given an array of integers “nums” and an integer “target”, return indices of the two
            //    numbers such that they add up to target.
            //    Example:
            //-Input: nums = [2, 7, 11, 15], target = 9
            //- Output: [0, 1]
            //- Explanation: Because nums[0] +nums[1] == 9, we return [0, 1].

            //int[] nums = [2, 7, 11, 15,6,12,90,10];
            //int target = 16;
            //int[] indicies = new int[2];

            //for (int i = 0; i < nums.Length; i++)
            //{
            //    for (int j = i+1; j < nums.Length; j++)
            //    {
            //        if (nums[i] + nums[j] == target)
            //        {
            //            indicies[0] = i;
            //            indicies[1] = j;
            //        }

            //    }
            //}

            //foreach (int n in indicies )
            //{
            //Console.WriteLine($"the result is : [{n}]");

            //}


            #endregion



        }
    }
}
