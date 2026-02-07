using System.Diagnostics;


{
    Console.WriteLine("Создаём тестовые файлы");

    string folder = "Test";
    if (!Directory.Exists(folder))
    {
        Directory.CreateDirectory(folder);
        CreateTestFiles(folder);
    }

    var spacesCount = CountSpacesInFolderParallel(folder);

    Console.WriteLine($"Общее количество пробелов {spacesCount}");



    int CountSpacesInFile(string filePath)
    {
        try
        {
            var content = File.ReadAllText(filePath);
            return content.Count(c => c == ' ');
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при чтении файла {filePath}: {ex.Message}");
            return 0;
        }
    }

    int CountSpacesInFolderParallel(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine($"Папка {folderPath} не существует");
            return 0;
        }

        string[] files = Directory.GetFiles(folderPath);

        Console.WriteLine($"В папке {folderPath} {files.Length} файл{(files.Length > 0 && files.Length < 5 ? "а" : "ов")} ");

        var stopwatch = Stopwatch.StartNew();

        var totalSpaces = 0;
        var lockObject = new object();

        Parallel.ForEach(files, filePath =>
        {
            var spaces = CountSpacesInFile(filePath);
            Console.WriteLine($"  {Path.GetFileName(filePath)}: {spaces} пробелов");

            lock (lockObject)
            {
                totalSpaces += spaces;
            }
        });

        stopwatch.Stop();
        Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");
        return totalSpaces;
    }

    void CreateTestFiles(string folder)
    {
        File.WriteAllText(Path.Combine(folder, "file1"), "Первый файл. Тут четыре пробела");
        File.WriteAllText(Path.Combine(folder, "file2"), "А в этом файле - восемь   пробелов");
        File.WriteAllText(Path.Combine(folder, "file3"), "И перенос\nи таб\tи пять пробелов ");
        return;
    }
}