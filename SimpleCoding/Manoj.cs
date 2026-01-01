using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleCoding
{


    public class Manoj

    {
        public static int[] numbers = { 1, 3, 5, 10, 2, 50, 8, 7, 6, 1, 1 };

        public static void Basnet()
        {
            Console.WriteLine("Welcome to my practical interview section. In this section, I will demonstrate the questions that are commonly asked during the interview exam. I hope you get my explanation.");
            Console.ReadLine();
        }



        public static int[] Sorting(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
            return arr;
        }
    }
}
