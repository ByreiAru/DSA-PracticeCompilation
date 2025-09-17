using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_PracticeCompilation {
    class Practice_3x5 {
        public static void InsertionSort() {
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
            Console.WriteLine("Sorting Insertion: ");

            for (int i = 1; i < arr.Length; i++) {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key) {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;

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
