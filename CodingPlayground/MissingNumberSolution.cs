using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class MissingNumberSolution
    {
        public int MissingNumber(int[] nums)
        {
            var sortedNums = nums.OrderBy(x => x).ToArray();
            for (int i = 0; i < nums.Length; i++)
            {
                if(sortedNums[i] != i)
                {
                    return i;
                }
            }
            return nums.Length;
        }
        public void Test()
        {
            int[] nums = { 3, 0, 1 };
            int result = MissingNumber(nums);
            Console.WriteLine($"Missing Number: {result}");
        }
    }
}
