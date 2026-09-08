using System;
using System.Collections.Generic;
using System.IO;

public class TestCSV
{
    public static List<CharacterData> characters = new List<CharacterData>();

    public static void Main(string[] args)
    {
        ReadCSVWithTryCatchFinally();

        WriteCSV();
    }

    public static void ReadCSV()
    {
        // CSV 파일 경로
        string csvFilePath = "data.csv";
        try
        {
            // CSV 파일 읽기
            string[] lines = System.IO.File.ReadAllLines(csvFilePath);
            foreach (string line in lines)
            {
                // 각 줄을 쉼표로 분리
                string[] values = line.Split(',');
                // 각 값 출력
                foreach (string value in values)
                {
                    Console.Write(value + " ");
                }
                Console.WriteLine();
            }
        }
        catch (System.IO.FileNotFoundException ex)
        {
            Console.WriteLine($"파일을 찾을 수 없습니다: {ex.Message}");
        }
        catch (System.IO.IOException ex)
        {
            Console.WriteLine($"파일 읽기 중 오류 발생: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"알 수 없는 오류 발생: {ex.Message}");
        }
    }

    public static void ReadCSVWithUsing()
    {
        // CSV 파일 경로
        string csvFilePath = "data.csv";
        try
        {
            // using 문을 사용하여 파일 읽기
            using (var reader = new System.IO.StreamReader(csvFilePath))
            {
                string? line;

                // 첫 번째 줄(헤더) 읽기
                line = reader.ReadLine();

                while ((line = reader.ReadLine()) != null)
                {
                    // 각 줄을 쉼표로 분리
                    string[] values = line.Split(',');
                    // 각 값 출력
                    foreach (string value in values)
                    {
                        Console.Write(value + " ");
                    }
                    Console.WriteLine();
                }
            }
        }
        catch (System.IO.FileNotFoundException ex)
        {
            Console.WriteLine($"파일을 찾을 수 없습니다: {ex.Message}");
        }
        catch (System.IO.IOException ex)
        {
            Console.WriteLine($"파일 읽기 중 오류 발생: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"알 수 없는 오류 발생: {ex.Message}");
        }
    }

    public static void ReadCSVWithTryCatchFinally()
    {
        // CSV 파일 경로
        string csvFilePath = "data.csv";

        characters.Clear(); // 기존 캐릭터 데이터 초기화

        try
        {
            // using 문을 사용하여 파일 읽기
            using (var reader = new System.IO.StreamReader(csvFilePath))
            {
                string? line;

                // 첫 번째 줄(헤더) 읽기
                line = reader.ReadLine();

                while ((line = reader.ReadLine()) != null)
                {
                    // 각 줄을 쉼표로 분리
                    string[] values = line.Split(',');

                    // 각 데이터를 변수 타입에 맞게 변환하여 CharacterData 객체 생성
                    CharacterData character = new CharacterData
                    {                        
                        ID = int.Parse(values[0]),                      // ID를 int로 변환
                        Type = Enum.Parse<CharacterType>(values[1]),    // Type을 CharacterType enum으로 변환
                        Name = values[2],                               // Name은 string 그대로 사용
                        HP = float.Parse(values[3])                     // HP를 float로 변환
                    };
                    characters.Add(character);
                }
            }
        }
        catch (System.IO.FileNotFoundException ex)
        {
            Console.WriteLine($"파일을 찾을 수 없습니다: {ex.Message}");
        }
        catch (System.IO.IOException ex)
        {
            Console.WriteLine($"파일 읽기 중 오류 발생: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"알 수 없는 오류 발생: {ex.Message}");
        }
        finally
        {
            // 읽은 캐릭터 데이터 출력
            Console.WriteLine("읽은 캐릭터 데이터:");
            foreach (var character in characters)
            {
                Console.WriteLine(character);
                Console.WriteLine(character.ToString());
            }
        }
    }

    public static void WriteCSV()
    {
        // CSV 파일 경로
        string csvFilePath = "save.csv";

        if(File.Exists(csvFilePath))
        {
            try
            {
                File.Delete(csvFilePath);
                Console.WriteLine("기존 CSV 파일이 삭제되었습니다.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"기존 CSV 파일 삭제 중 오류 발생: {ex.Message}");
                return; // 파일 삭제 실패 시 종료
            }
        }

        try
        {
            using (var writer = new StreamWriter(csvFilePath))
            {
                // 헤더 작성
                writer.WriteLine("ID,Type,Name,HP");
                // 캐릭터 데이터 작성
                foreach (var character in characters)
                {
                    writer.WriteLine($"{character.ID},{character.Type},{character.Name},{character.HP}");
                }
            }
            Console.WriteLine("CSV 파일이 성공적으로 작성되었습니다.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"파일 쓰기 중 오류 발생: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"알 수 없는 오류 발생: {ex.Message}");
        }
    }
}



public enum CharacterType
{
    Warrior,
    Mage,
    Archer,
    Healer,
    Rogue,
}

public class CharacterData
{
    public int ID { get; set; }

    public CharacterType Type { get; set; }

    public string Name { get; set; }
    
    public float HP { get; set; }

    public CharacterData() { }

    public CharacterData(int id, CharacterType type, string name, float hp)
    {
        ID = id;
        Type = type;
        Name = name;
        HP = hp;
    }

    public override string ToString()
    {
        return $"ID: {ID}, Type: {Type}, Name: {Name}, HP: {HP}";
    }
}
