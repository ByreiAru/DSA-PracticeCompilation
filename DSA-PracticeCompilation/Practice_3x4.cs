using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_PracticeCompilation {
    class Practice_3x4 {
        public static void SelectionSort() {
            try {
                int[] arr = { 64, 25, 12, 22, 11 };
                int[] sortedArr = sort(arr);

            } catch (Exception e) {
                Console.WriteLine("Error Encountered. ");

            } finally {
                Console.WriteLine("Code Run. ");

            }
        }

        public static int[] sort(int[] arr) {
            Console.WriteLine("Sorting Selection: ");

            for (int i = 0; i < arr.Length - 1; i++) {
                int minIndex = i;
                for (int j = i + 1; j < arr.Length; j++) {
                    minIndex = (arr[j] < arr[minIndex]) ? j : minIndex;
                }
                (arr[i], arr[minIndex]) = (arr[minIndex], arr[i]);
                printSortingArray(arr);
            }
            return arr;
        }

        public static void printSortingArray(int[] sorting) {
            foreach (int arrNum in sorting) {
                Console.Write($"{arrNum} | ");
            }
            Console.WriteLine("");
        }
    }
}
