using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

class Program
{
    static void Main(string[] args)
    {
        // Пути к файлам
        string inputPath = "input.json";   // файл с исходными данными
        string outputPath = "output.json"; // файл куда сохранить результат

        try
        {
            // Читаем исходный json
            string jsonString = File.ReadAllText(inputPath);

            // Десериализуем в список словарей (ключ-значение)
            var data = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(jsonString);

            // Готовим список для результата
            var result = new List<Dictionary<string, object>>();

            foreach (var item in data)
            {
                if (item.ContainsKey("TaskNumber"))
                {
                    result.Add(new Dictionary<string, object>
                    {
                        { "id", item["TaskNumber"] }
                    });
                }
                else if (item.ContainsKey("id"))
                {
                    result.Add(new Dictionary<string, object>
                    {
                        { "id", item["id"] }
                    });
                }
            }

            // Опции форматирования JSON
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            // Сохраняем в файл
            string outputJson = JsonSerializer.Serialize(result, options);
            File.WriteAllText(outputPath, outputJson);

            Console.WriteLine("Файл успешно обработан! Результат сохранён в " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }
}
