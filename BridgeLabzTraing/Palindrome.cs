using System;

namespace BridgeLabzTraing
{
    internal class Palindrome
    {
        static bool IsPalindrome(string str)
        {
            int l = 0;
            int r = str.Length - 1;

            while (l < r)
            {
                if (str[l] != str[r])
                {
                    return false;
                }
                l++;
                r--;
            }
            return true;
        }

        static void Main(string[] arg)
        {
            Console.WriteLine("Enter a string: ");
            string str = Console.ReadLine(); 

            bool value = IsPalindrome(str);
            if (value)
            {
                Console.WriteLine(str + " is a palindrome");
            }
            else
            {
                Console.WriteLine(str + " is not a palindrome");
            }
        }
    }
}
