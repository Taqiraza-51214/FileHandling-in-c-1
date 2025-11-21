using System;
//using System.Runtime.CompilerServices;
//using System.Runtime.InteropServices;
class Program
{
    static void Main()
    {
        // Create a File in the Directory

        string filePath = @"C:\Users\HP EliteBook\source\repos\FileHandling in c#\FileHandling in c#\Resume.txt";
        //System.IO.File.WriteAllText(filePath, "Hello, World!");
        //string content = System.IO.File.ReadAllText(filePath);
        //Console.WriteLine(content);
        File.Create(filePath);
        if (System.IO.File.Exists(filePath))
        {
            Console.WriteLine("File created successfully.");
        }
        else
        {
            Console.WriteLine("File creation failed.");
        }
        Console.ReadKey();

        // How we can Write Text to a File in C#

        string filePaths = @"C:\Users\HP EliteBook\source\repos\FileHandling in c#\Resume.txt";
        File.WriteAllText(filePaths, "Hello, World!");
        // Add new text to the existing file
        File.AppendAllText(filePaths, "\nWelcome to C# File Handling.");

        //How we can Read Text from a File in C#
        string filePath1 = @"C:\Users\HP EliteBook\source\repos\FileHandling in c#\Resume.txt";
        File.ReadAllText(filePath1);
        Console.WriteLine(File.ReadAllText(filePath1));
    }
}