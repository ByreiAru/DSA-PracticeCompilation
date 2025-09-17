using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_PracticeCompilation {
    class Practice_3x6 {
        public static void BubbleSort() {
            try {
                int[] arr = { 64, 25, 12, 22, 11 };
                int[] sortedArr = sort(arr);

            } catch (Exception e) {
                Console.WriteLine("Error Encountered. ");

            } finally {
                Console.WriteLine("Code Run.\n");

            }

        }

        public static int[] sort(int[] arr) {
            Console.WriteLine("Sorting Bubble: ");

            for (int i = 0; i < arr.Length - 1; i++) {
                for (int j = 0; j < arr.Length - 1-i; j++) {
                    if (arr[j] > arr[j + 1]) {

                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);

                    }
                }
                printSortingArray(arr);
            }
            return arr;
        }

        //PRINT ITERATION
        public static void printSortingArray(int[] sorting) {
            foreach (int arrNum in sorting) {
                Console.Write($"{arrNum} | ");
            }
            Console.WriteLine("");
        }

    }
}
