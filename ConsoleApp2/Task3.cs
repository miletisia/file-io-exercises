namespace ConsoleApp2;

    public class Task3
    {
        public static void Main3()
        {
            byte[] blockA = { 0, 1, 2, 3 };
            byte[] blockB = { 4, 5, 6 };

            using (var stream = new FileStream("./test.txt", FileMode.OpenOrCreate))
            {
                stream.Write(blockA, 0, blockA.Length);
                stream.Position = 1024;
                stream.Write(blockB, 0, blockB.Length);
            }

            using (var stream = new FileStream("./test.txt", FileMode.Open, FileAccess.Read))
            {
                byte[] readA = new byte[blockA.Length];
                stream.ReadExactly(readA, 0, blockA.Length);
                bool matchesA = blockA.SequenceEqual(readA);
                
                stream.Position = 1024;
                byte[] readB = new byte[blockB.Length];
                stream.ReadExactly(readB, 0, blockB.Length);
                bool matchesB = blockB.SequenceEqual(readB);

                Console.WriteLine($"blockA: {matchesA}");
                Console.WriteLine($"blockB: {matchesB}");
            }
        }
    }
