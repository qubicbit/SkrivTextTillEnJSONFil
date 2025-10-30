using System.Text.Json;

namespace SkrivTextTillEnJSONFil
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("--------Ov1-----------");

            Console.Write("Namn:");
            string name = Console.ReadLine();
            Console.Write("Ålder:");
            int age = int.Parse(Console.ReadLine());

            //string name = "Alice";
            //int age = 30;

            var user = new User
            {
                Name = name,
                Age = age
            };

            // Skapa Json
            var jsonData = JsonSerializer.Serialize(user);


            // sätt filnamn 
            string userFileName = "user.json";

            // spara filen i Data-mappen i projekt mappen
            string filePath = GetDataFilePath(userFileName);

            // Skriv JSON-strängen till fil
            File.WriteAllText(filePath, jsonData);

            // för att lägga till fler rader. 
            // File.AppendAllText(filePath, jsonData);

            ShowFilePath(filePath, "Filen sparades till");

        }


        private static void ShowFilePath(string filePath, string text)
        {
            string path = Path.GetFullPath(filePath);
            Console.WriteLine($"{text}: {path}");
        }

        private static string GetDataFilePath(string fileName)
        {
            string projectRoot = Path.Combine(AppContext.BaseDirectory, "..", "..", "..");
            string dataFolder = Path.Combine(projectRoot, "Data");
            // Skapa mappen i projektroten
            Directory.CreateDirectory(dataFolder);
            string filePath = Path.Combine(dataFolder, fileName);
            return filePath;
        }




    }
}
