using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class Construct2DArraySolution
    {
        public int[][] Construct2DArray(int[] original, int m, int n)
        {
            if (original.Length != m * n)
                return new int[0][];

            int[][] result = new int[m][];
            for (int i = 0; i < m; i++)
                result[i] = new int[n];

            int counter = 0;
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    result[i][j] = original[counter];
                    counter++;
                }
            }
            return result;
        }

        public void Test()
        {
            int[] original = { 1, 2, 3, 4 };
            int m = 2;
            int n = 2;
            int[][] result = Construct2DArray(original, m, n);
            Console.WriteLine("Result:");
            for (int i = 0; i < result.Length; i++)
            {
                Console.WriteLine(string.Join(", ", result[i]));
            }
        }
    }
}
