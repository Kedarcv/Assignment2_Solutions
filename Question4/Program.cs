using System;
using System.IO;

namespace Question4 {
    class Program {
        static void Main() {
            int n = 0;
            while(true) {
                Console.Write("Enter N (5-15): ");
                if(int.TryParse(Console.ReadLine(), out n) && n >= 5 && n <= 15) break;
                Console.WriteLine("Invalid input. Must be an integer between 5 and 15.");
            }
            string content = "";
            for(int i = 1; i <= n; i++) {
                for(int j = 1; j <= n; j++) {
                    content += $"{i*j,4}";
                }
                content += Environment.NewLine;
            }
            string file = $"MultiplicationTable_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            File.WriteAllText(file, content);
            Console.WriteLine($"Table saved to: {Path.GetFullPath(file)}\n");
            Console.WriteLine("Reading file contents back:");
            Console.WriteLine(File.ReadAllText(file));
        }
    }
}