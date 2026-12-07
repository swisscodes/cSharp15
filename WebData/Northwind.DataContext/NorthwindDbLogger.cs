using static System.Environment;
namespace Northwind.EntityModels;

// It is convenient to use the same namespace as the other 
// project so we can just import this one namespace to get 
// everything we need.

public class NorthwindDbLogger
{ 
    public static void WriteLine(string message)
    { 
        string folder = Path.Combine(GetFolderPath(SpecialFolder.DesktopDirectory), "book-logs");

        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        string dateTimeStamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

        string path = Path.Combine(folder, $"northwindlog-{dateTimeStamp}.txt");
        using StreamWriter textFile = File.AppendText(path);
        textFile.WriteLine(message);
    }
}