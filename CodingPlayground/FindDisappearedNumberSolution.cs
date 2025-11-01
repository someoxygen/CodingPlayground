using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class FindDisappearedNumberSolution
    {
        public IList<int> FindDisappearedNumbers(int[] nums)
        {
            var n = nums.Length;
            for (int i = 0; i < n; i++)
            {
                int idx = Math.Abs(nums[i]) - 1;
                if (nums[idx] > 0)
                    nums[idx] = -nums[idx];
            }

            var result = new List<int>();
            for (int i = 0; i < n; i++)
            {
                if (nums[i] > 0)
                    result.Add(i + 1);
                else
                    nums[i] = -nums[i];
            }
            return result;
        }
        public void Test()
        {
            int[] nums = { 4, 3, 2, 7, 8, 2, 3, 1 };
            IList<int> result = FindDisappearedNumbers(nums);
            Console.WriteLine("Disappeared Numbers: " + string.Join(", ", result));
        }
    }
}
