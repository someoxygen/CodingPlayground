using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class FindNumbersSolution
    {
        public int FindNumbers(int[] nums)
        {
            int evenDigits = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if ((nums[i].ToString().Replace("-", "").Length) % 2 == 0)
                {
                    evenDigits++;
                }
            }
            return evenDigits;
        }
        public void Test()
        {
            int[] nums = { 12, 345, 2, 6, -7896 };
            int result = FindNumbers(nums);
            Console.WriteLine($"Find Numbers with Even Digits: {result}");
        }
    }
}
