using System.Threading.Channels;

namespace ConsoleApp2;

class Program
{
    static void Main(string[] args)
    {
       string text = "Hello World!\n " +
                     "I don't like the weather today.";
       
       Directory.CreateDirectory("reports");
       File.WriteAllText("reports/daily.txt", text);
       
       string readText = File.ReadAllText("reports/daily.txt");
       
       if(readText == text)
           Console.WriteLine("Saved OK");

       Console.WriteLine();

       Task2.Main2();
       Console.WriteLine();
       Task3.Main3();
       Console.WriteLine();
       Task4.Main4();

    }
}

