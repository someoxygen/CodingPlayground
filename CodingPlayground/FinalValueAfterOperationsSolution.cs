using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class FinalValueAfterOperationsSolution
    {
        public int FinalValueAfterOperations(string[] operations)
        {
            int x = 0;
            for (int i = 0; i < operations.Length; i++)
            {
                if (operations[i].Contains("++"))
                {
                    x++;
                }
                else
                {
                    x--;
                }
            }
            return x;
        }
        public void Test()
        {
            string[] operations = { "--X", "X++", "X++" };
            int result = FinalValueAfterOperations(operations);
            Console.WriteLine("Final Value of X: " + result);
        }
    }
}
