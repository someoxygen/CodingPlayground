using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class PlusOneSolution
    {
        public int[] PlusOne(int[] digits)
        {
            if (digits == null || digits.Length == 0)
            {
                return new int[] { 1 };
            }

            for(int i = digits.Length - 1; i >= 0; i--)
            {
                if (digits[i] < 9)
                {
                    digits[i]++;
                    return digits;
                }
                digits[i] = 0;
            }

            return digits.Prepend(1).ToArray();
        }
        public void Test()
        {
            int[] digits = { 1, 2, 3 };
            int[] result = PlusOne(digits);
            Console.WriteLine($"Result: [{string.Join(", ", result)}]");
        }
    }
}
