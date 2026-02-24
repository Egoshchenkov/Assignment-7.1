using System.Text;

namespace Assignment_7._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1.

            int[] arr = { 10, 5, 7, 3, 1, 14, 22, 2};
            SelectionSort(arr);

            Console.WriteLine("After sort:");
            foreach (int i in arr) 
                Console.Write(i + " ");

            // 2.

            string word1 = "abc", word2 = "pqr";

            Console.WriteLine("\nAfter merge:" + MergeStrings(word1, word2));

            word1 = "ab";
            word2 = "pqrs";

            Console.WriteLine("\nAfter merge:" + MergeStrings(word1, word2));
        }

        public static void SelectionSort(int[] arr)
        {

            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = i, temp;

                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[min])
                        min = j;
                }

                temp = arr[i];
                arr[i] = arr[min];
                arr[min] = temp;
            }
        }

        public static string MergeStrings(string strOne, string strTwo)
        {
            StringBuilder sb = new StringBuilder();
            string biggerString, smallerString;

            if(strOne.Length > strTwo.Length)
            {
                biggerString = strOne;
                smallerString = strTwo;
            }
            else
            {
                smallerString = strOne;
                biggerString = strTwo;
            }

                for (int i = 0; i < smallerString.Length; i++)
                {
                    sb.Append(strOne[i]);
                    sb.Append(strTwo[i]);
                }

            for (int i = smallerString.Length; i < biggerString.Length; i++)
            {
                sb.Append(biggerString[i]);
            }

            return sb.ToString();
        }
    }
}
