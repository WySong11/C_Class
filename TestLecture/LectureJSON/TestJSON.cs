using System;
using static System.Console;
using System.Text.Json;
using System.IO;
using System.Collections.Generic;

public class TestJSON
{
    public static void Main()
    {
        //WriteJson();

        Person person = new Person("Alice", 30, "New York", new Position(1.1f, 2.2f, 3.0f));
        Person person1 = new Person("Bob", 25, "Los Angeles", new Position(4.0f, 5.5f, 6.0f));
        Person person2 = new Person("Charlie", 35, "Chicago", new Position(7.0f, 8.7f, 9.0f));

        List<Person> people = new List<Person> { person, person1, person2 };

        WriteJson(people);

        ReadJsonList();

        /*        // JSON 파일 경로
                string jsonFilePath = "data.json";
                try
                {
                    // JSON 파일 읽기
                    string jsonString = System.IO.File.ReadAllText(jsonFilePath);
                    // JSON 문자열을 객체로 변환
                    var jsonObject = JsonSerializer.Deserialize<object>(jsonString);
                    // JSON 객체 출력
                    WriteLine(JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true }));
                }
                catch (System.IO.FileNotFoundException ex)
                {
                    WriteLine($"파일을 찾을 수 없습니다: {ex.Message}");
                }
                catch (System.IO.IOException ex)
                {
                    WriteLine($"파일 읽기 중 오류 발생: {ex.Message}");
                }
                catch (JsonException ex)
                {
                    WriteLine($"JSON 파싱 중 오류 발생: {ex.Message}");
                }
                catch (Exception ex)
                {
                    WriteLine($"알 수 없는 오류 발생: {ex.Message}");
                }*/
    }

    public static void WriteJson()
    {
               // JSON 파일 경로
        string jsonFilePath = "output.json";
        try
        {
            Person person = new Person("Alice", 30, "New York", new Position(1.0f, 2.0f, 3.0f));

            // 객체를 JSON 문자열로 변환
            // WriteIndented 옵션을 사용하여 들여쓰기된 JSON 문자열 생성
            string jsonString = JsonSerializer.Serialize(person, new JsonSerializerOptions { WriteIndented = true });

            // JSON 문자열을 파일에 쓰기
            File.WriteAllText(jsonFilePath, jsonString);
        }
        catch (System.IO.IOException ex)
        {
            WriteLine($"파일 쓰기 중 오류 발생: {ex.Message}");
        }
        catch (JsonException ex)
        {
            WriteLine($"JSON 직렬화 중 오류 발생: {ex.Message}");
        }
        catch (Exception ex)
        {
            WriteLine($"알 수 없는 오류 발생: {ex.Message}");
        }
    }

    public static void WriteJson(List<Person> people)
    {
        // JSON 파일 경로
        string jsonFilePath = "output.json";
        try
        {
            // 객체를 JSON 문자열로 변환
            string jsonString = JsonSerializer.Serialize(people, new JsonSerializerOptions { WriteIndented = true });

            // JSON 문자열을 파일에 쓰기
            File.WriteAllText(jsonFilePath, jsonString);
        }
        catch (System.IO.IOException ex)
        {
            WriteLine($"파일 쓰기 중 오류 발생: {ex.Message}");
        }
        catch (JsonException ex)
        {
            WriteLine($"JSON 직렬화 중 오류 발생: {ex.Message}");
        }
        catch (Exception ex)
        {
            WriteLine($"알 수 없는 오류 발생: {ex.Message}");
        }
    }

    public static void ReadJson()
    {
        // JSON 파일 경로
        string jsonFilePath = "output.json";
        try
        {
            // JSON 파일 읽기
            string jsonString = File.ReadAllText(jsonFilePath);
            // JSON 문자열을 객체로 변환
            Person person = JsonSerializer.Deserialize<Person>(jsonString);
            // 객체 출력
            WriteLine($"Name: {person.Name}, Age: {person.Age}, City: {person.City}");
        }
        catch (System.IO.FileNotFoundException ex)
        {
            WriteLine($"파일을 찾을 수 없습니다: {ex.Message}");
        }
        catch (System.IO.IOException ex)
        {
            WriteLine($"파일 읽기 중 오류 발생: {ex.Message}");
        }
        catch (JsonException ex)
        {
            WriteLine($"JSON 파싱 중 오류 발생: {ex.Message}");
        }
        catch (Exception ex)
        {
            WriteLine($"알 수 없는 오류 발생: {ex.Message}");
        }
    }

    public static void ReadJsonList()
    {
        // JSON 파일 경로
        string jsonFilePath = "output.json";
        try
        {
            // JSON 파일 읽기
            string jsonString = File.ReadAllText(jsonFilePath);

            // JSON 문자열을 객체 리스트로 변환
            List<Person>? people = JsonSerializer.Deserialize<List<Person>>(jsonString);

            // 객체 리스트 출력
            if (people != null)
            {
                foreach (var person in people)
                {
                    WriteLine(person);
                }
            }
        }
        catch (System.IO.FileNotFoundException ex)
        {
            WriteLine($"파일을 찾을 수 없습니다: {ex.Message}");
        }
        catch (System.IO.IOException ex)
        {
            WriteLine($"파일 읽기 중 오류 발생: {ex.Message}");
        }
        catch (JsonException ex)
        {
            WriteLine($"JSON 파싱 중 오류 발생: {ex.Message}");
        }
        catch (Exception ex)
        {
            WriteLine($"알 수 없는 오류 발생: {ex.Message}");
        }
    }
}

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }

    public Position Pos { get; set; } = new Position();

    //public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Field 는 JSON 직렬화 할 때 직렬화 되지 않음.
    // id 는 JSON 직렬화 할 때 직렬화 되지 않음.
    public int id = 0;

    // JSON 직렬화 할 때 Property 만 직렬화 함.
    public double _createdAt { get; set; } = DateTime.Now.Ticks;

    public Person() { }

    public Person(string name, int age, string city, Position pos)
    {
        Name = name;
        Age = age;
        City = city;
        Pos = pos;
        _createdAt = DateTime.Now.Ticks;
    }

    public override string ToString()
    {
        DateTime createdAt = new DateTime((long)_createdAt);

        return $"Name: {Name}, Age: {Age}, City: {City}, Position: ({Pos.x}, {Pos.y}, {Pos.z}), CreatedAt: {createdAt}";
    }
}

public class  Position
{
    public float x { get; set; }
    public float y { get; set; }
    public float z { get; set; }

    public Position() { }

    public Position(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

}