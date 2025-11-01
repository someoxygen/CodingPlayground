using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class GetConcatenationSolution
    {
        public int[] GetConcatenation(int[] nums)
        {
            int[] ans = new int[nums.Length * 2];
            int counter = 0;
            for (int i = 1; i <= 2; i++)
            {
                for (int j = 0; j < nums.Length; j++)
                {
                    ans[counter] = nums[j];
                    counter++;
                }
            }
            return ans;
        }
        public void Test()
        {
            int[] nums = { 1, 2, 1 };
            int[] result = GetConcatenation(nums);
            Console.WriteLine("Concatenated Array: " + string.Join(", ", result));
        }
    }
}
