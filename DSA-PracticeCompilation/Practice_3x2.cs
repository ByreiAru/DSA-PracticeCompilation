using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DSA_PracticeCompilation {
    class Practice_3x2 {
        public static void Array2D() {
            int[,] multiplicationTable = new int[5, 5];
            for (int row = 0; row < multiplicationTable.GetLength(0); row++) {
                for (int col = 0; col < multiplicationTable.GetLength(1); col++) {
                    multiplicationTable[row, col] = (row + 1) * (col + 1);
                }
            }

            for (int row = 0; row < multiplicationTable.GetLength(0); row++) {
                for (int col = 0; col < multiplicationTable.GetLength(1); col++) {
                    Console.Write($"\t{multiplicationTable[row, col]} \t|\t");
                }
                Console.WriteLine("\n-----------------------------------------------------------------------------------------------------------------");
            }
        }
    }
}
