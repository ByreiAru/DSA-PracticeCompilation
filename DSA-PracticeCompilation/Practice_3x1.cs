using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace DSA_PracticeCompilation {
    public class Practice_3x1 {
        public static void introCulture() {
            string[] months = new string[12];
            for (int month = 1; month <= 12; month++) {
                DateTime firstDay = new DateTime(DateTime.Now.Year, month, 1);
                string name = firstDay.ToString("MMMM", CultureInfo.CreateSpecificCulture("de"));
                months[month - 1] = name;
            }
            foreach (string month in months) {
                Console.WriteLine($"----> {month}");
            }

        }
    }
}