using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class SmallerNumbersThanCurrentSolution
    {
        public int[] SmallerNumbersThanCurrent(int[] nums)
        {
            int[] smallerNumbersCount = new int[nums.Length];
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = 0; j < nums.Length; j++)
                {
                    if (nums[i] > nums[j])
                    {
                        smallerNumbersCount[i] += 1;
                    }
                }
            }
            return smallerNumbersCount;
        }
        public void Test()
        {
            int[] nums = { 8, 1, 2, 2, 3 };
            int[] result = SmallerNumbersThanCurrent(nums);
            Console.WriteLine($"Smaller Numbers Than Current: [{string.Join(", ", result)}]");
        }
    }
}
