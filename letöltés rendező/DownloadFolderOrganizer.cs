using System.IO;
using System;
using System.Collections.Generic;

namespace letöltés_rendező
{
    internal class DownloadFolderOrganizer
    {
        static void Main(string[] args)
        {
            string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string path = Path.Combine(userFolder, "Downloads");
            if (!Directory.Exists(path))
            {
                Console.WriteLine("This folder does not exist!");
                return;
            }
            string[] files = Directory.GetFiles(path);
            Console.WriteLine($"{files.Length} files");
            Console.ReadKey();
            foreach( string file in files )
            {
                string extension = Path.GetExtension( file ).ToLower();
                string fileName = Path.GetFileName( file );
                string destinationFolderName = "Other";
                switch (extension)
                {
                    //Photos
                    case ".jpg": case ".png": case ".jpeg": case ".gif": case ".bmp": case ".svg": case ".webp":
                        destinationFolderName = "Photos";
                        break;
                    //Documents
                    case ".pdf": case ".doc": case ".docx": case ".txt":  case ".odt": case ".rtf": //textfiles
                    case ".xlsx": case ".csv": case ".xls": case ".ods": //table
                    case ".ppt": case ".pptx": case ".odp": //PowerPoint
                        destinationFolderName = "Documents";
                        break;
                    //Videos
                    case ".mp4": case ".avi": case ".mkv": case ".mov": case ".wmv":
                        destinationFolderName = "Videos";
                        break;
                    //Zipped files
                    case ".zip": case ".rar": case ".7z": case ".tar": case ".gz":
                        destinationFolderName = "Zipped files";
                        break;
                    //Programs
                    case ".exe": case ".css": case ".py": case ".js": case ".msi": case ".bat": case ".sh":
                    case ".html": case ".json": case ".xml": case ".astro":
                        destinationFolderName = "Programs";
                        break;


                }
                string destinationFolderPath = Path.Combine(path, destinationFolderName);
                if (!Directory.Exists(destinationFolderPath))
                {
                    Directory.CreateDirectory(destinationFolderPath);
                }
                
                try
                {
                    string newPlace = Path.Combine(destinationFolderPath, fileName);
                    if (!File.Exists(newPlace))
                    {
                        File.Move(file, newPlace);
                        Console.WriteLine($"[OK] {fileName} --> {destinationFolderName}");
                    }
                    else
                    {
                        Console.WriteLine($"[SKIP] {fileName} exist in {destinationFolderName}");
                    }
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[FAIL] {fileName} --> {destinationFolderName} : {ex.Message}");
                }


            }
            Console.WriteLine("\n Finished!");
            Console.ReadKey();


        }
    }
}
