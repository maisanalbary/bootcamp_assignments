using System;
using System.Collections.Generic;
using System.Text;

namespace assignment2_as_a_fun_in_a_class.Class1;

    public class Class1
    {
        // function 
        public void Count(string word) {

            // to count how many times each letter appears
            
            string input = word;
            Dictionary<char, int> counterChar = new Dictionary<char, int>();

            foreach (var item in input)
            {
                if (counterChar.ContainsKey(item))
                {
                    counterChar[item]++;
                }
                else { counterChar[item] = 1; }
            }

            // print the letters repeated more than two times 
            foreach (var item in counterChar)
        { 
                {
                    Console.WriteLine($"{item.Key} : {item.Value}");
                }
            }
        }
    } 
