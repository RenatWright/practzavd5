using System;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }
}

class Serializer
{
    public static void SerializeToJson<T>(T obj, string path)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(obj, options);
        File.WriteAllText(path, json);
    }

    public static T DeserializeFromJson<T>(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<T>(json);
    }

    public static void SerializeToXml<T>(T obj, string path)
    {
        var serializer = new XmlSerializer(typeof(T));
        using (var stream = new FileStream(path, FileMode.Create))
        {
            serializer.Serialize(stream, obj);
        }
    }

    public static T DeserializeFromXml<T>(string path)
    {
        var serializer = new XmlSerializer(typeof(T));
        using (var stream = new FileStream(path, FileMode.Open))
        {
            return (T)serializer.Deserialize(stream);
        }
    }
}

class Program
{
    static void Main()
    {
        var person = new Person
        {
            Name = "Renat Bondarenko",
            Age = 19,
            Email = "bondarenko_renat@umsf.dp.ua"
        };

        string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "person.json");
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "person.xml");

        Serializer.SerializeToJson(person, jsonPath);
        Serializer.SerializeToXml(person, xmlPath);

        Console.WriteLine("Serialized to:");
        Console.WriteLine(jsonPath);
        Console.WriteLine(xmlPath);
        Console.WriteLine();

        var pFromJson = Serializer.DeserializeFromJson<Person>(jsonPath);
        var pFromXml = Serializer.DeserializeFromXml<Person>(xmlPath);

        Console.WriteLine("Deserialized from JSON:");
        Console.WriteLine($"Name: {pFromJson.Name}, Age: {pFromJson.Age}, Email: {pFromJson.Email}");
        Console.WriteLine();

        Console.WriteLine("Deserialized from XML:");
        Console.WriteLine($"Name: {pFromXml.Name}, Age: {pFromXml.Age}, Email: {pFromXml.Email}");
    }
}
