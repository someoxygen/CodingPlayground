using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPlayground
{
    public class FindWordsContainingSolution
    {
        public IList<int> FindWordsContaining(string[] words, char x)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < words.Length; i++)
            {
                if(words[i].Contains(x))
                {
                    result.Add(i);
                }
            }
            return result;
        }
        public void Test()
        {
            string[] words = { "apple", "banana", "cherry", "date" };
            char x = 'a';
            IList<int> result = FindWordsContaining(words, x);
            Console.WriteLine("Indices of words containing '" + x + "': " + string.Join(", ", result));
        }
    }
}
