namespace ConsoleApp2;

public class Task2
{
   public static void Main2()
   {
      Directory.CreateDirectory("inbox");
      File.WriteAllText("inbox/one.txt", "Hello World!!!");
      File.WriteAllText("inbox/two.txt", "Hi!");

      var files = Directory.EnumerateFiles("inbox");
      int count = 0;

      foreach (var path in files)
      {
         string fileName = Path.GetFileName(path);
         var info = new FileInfo(path);
         Console.WriteLine($"{fileName}: {info.Length}");
         count++;
      }

      Console.WriteLine($"Total files: {count}");
   }
}