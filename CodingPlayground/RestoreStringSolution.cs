using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class RestoreStringSolution
    {
        public string RestoreString(string s, int[] indices)
        {
            string result = "";
            for(int i = 0; i < indices.Length; i++)
            {
                int index = Array.IndexOf(indices, i);
                result += s[index];
            }
            return result;
        }
        public void Test()
        {
            string s = "codeleet";
            int[] indices = { 4, 5, 6, 7, 0, 2, 1, 3 };
            string result = RestoreString(s, indices);
            Console.WriteLine("Restored String: " + result);
        }
    }
}
