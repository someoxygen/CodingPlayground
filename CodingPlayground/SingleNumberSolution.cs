using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class SingleNumberSolution
    {
        public int SingleNumber(int[] nums)
        {
            int result = 0;
            for(int i = 0; i < nums.Length; i++)
            {
                result ^= nums[i];
            }
            return result;
        }
        public void Test()
        {
            int[] nums = { 4, 1, 2, 1, 2 };
            int result = SingleNumber(nums);
            Console.WriteLine($"Single Number: {result}");
        }
    }
}
