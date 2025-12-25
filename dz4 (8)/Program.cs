using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Введіть шлях до директорії джерела:");
        string sourceDir = Console.ReadLine() ?? "";

        Console.WriteLine("Введіть шлях до директорії приймача:");
        string targetDir = Console.ReadLine() ?? "";

        if (!Directory.Exists(sourceDir))
        {
            Console.WriteLine("Директорія джерела не існує.");
            return;
        }

        if (!Directory.Exists(targetDir))
        {
            Console.WriteLine("Директорія приймача не існує. Створюємо...");
            Directory.CreateDirectory(targetDir);
        }

        Console.WriteLine("Починаємо пошук і перенесення унікальних файлів...");

        await Task.Run(() => ProcessFiles(sourceDir, targetDir));

        Console.WriteLine("Операція завершена.");
    }

    static void ProcessFiles(string sourceDir, string targetDir)
    {
        var hashSet = new HashSet<string>(); 

        string[] files = Directory.GetFiles(sourceDir);

        foreach (string file in files)
        {
            try
            {
                string fileHash = GetFileHash(file);

                if (!hashSet.Contains(fileHash))
                {
                    hashSet.Add(fileHash);

                    string fileName = Path.GetFileName(file);
                    string destPath = Path.Combine(targetDir, fileName);

                    destPath = GetUniqueFilePath(destPath);

                    File.Move(file, destPath);

                    Console.WriteLine($"Перенесено файл: {fileName}");
                }
                else
                {
                    Console.WriteLine($"Пропущено дублікат: {Path.GetFileName(file)}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка обробки файлу {file}: {ex.Message}");
            }
        }
    }

    static string GetFileHash(string filePath)
    {
        using var sha256 = SHA256.Create();
        using var stream = File.OpenRead(filePath);
        byte[] hashBytes = sha256.ComputeHash(stream);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
    }

    static string GetUniqueFilePath(string filePath)
    {
        string dir = Path.GetDirectoryName(filePath) ?? "";
        string name = Path.GetFileNameWithoutExtension(filePath);
        string ext = Path.GetExtension(filePath);

        int count = 1;
        string newFullPath = filePath;

        while (File.Exists(newFullPath))
        {
            newFullPath = Path.Combine(dir, $"{name}({count}){ext}");
            count++;
        }

        return newFullPath;
    }
}
