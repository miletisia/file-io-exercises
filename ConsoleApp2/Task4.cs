using System.Text;

namespace ConsoleApp2;

public class Task4
{
    public static void Main4()
    {
        using (var writer = new StreamWriter("log.txt", false, Encoding.UTF8))
        {
            writer.WriteLine("INFO Сервис запущен");
            writer.WriteLine("INFO User logged in");
            writer.WriteLine("ERROR File not found");
            writer.WriteLine("INFO Report saved");
            writer.WriteLine("ERROR Connection lost");
        }
        
        int errorCount = 0;
        using (var reader = new StreamReader("log.txt", Encoding.UTF8))
        {
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                if(line is not null && line.Contains("ERROR")) 
                    errorCount++;
            }

            Console.WriteLine(errorCount);
        }
    }
}