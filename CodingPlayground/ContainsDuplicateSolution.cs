using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class ContainsDuplicateSolution
    {
        public bool ContainsDuplicate(int[] nums)
        {
            return nums.Length != nums.Distinct().Count();
        }
        public void Test()
        {
            int[] nums = { 1, 2, 3, 1 };
            bool result = ContainsDuplicate(nums);
            Console.WriteLine($"Contains Duplicate: {result}");
        }
    }
}
