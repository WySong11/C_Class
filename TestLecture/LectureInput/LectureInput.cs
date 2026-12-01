using System;
using static System.Console;

namespace LectureInput
{
    public enum ItemParse
    {
        ItemType = 1000,
        WeaponType = 100,
    }

    public enum ItemType
    {
        Weapon = 1,
        Armor = 2,
        Potion = 3,
        Accessory = 4,   
    }

    public enum  WeaponType
    {
        Sword = 100,
        Axe = 200,
        Bow = 300,
        Staff = 400,
        Dagger = 500,
    }

    public enum DaysOfWeek
    {
        Monday = 1,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday,

        May = 20,
        June,

        November = 30,
        December,
    }


    public class LectureInput
    {
        static void Main(string[] args)
        {
            // WriteLine() : 콘솔에 문자열 출력 후 줄바꿈
            //Console.WriteLine("Hello, World 1!");

            // Write() : 콘솔에 문자열 출력 후 줄바꿈 없음
            //Console.Write("Hello, World 2!");
            //Console.Write("Hello, World 3!");

 /*           Console.Write("Input First Number : ");
            string num1 = Console.ReadLine(); // 콘솔에서 한 줄 입력 받기

            Console.Write("Input Second Number : ");
            string num2 = Console.ReadLine(); // 콘솔에서 한 줄 입력 받기

            int a = int.Parse(num1); // 문자열을 정수로 변환
            int b = int.Parse(num2); // 문자열을 정수로 변환

            //int.TryParse(num1, out int parsedNum1); // 문자열을 정수로 변환
            //int.TryParse(num2, out int parsedNum2); // 문자열을 정수로 변환

            Console.WriteLine($"{a} + {b} = {a + b}");
            Console.WriteLine($"{a} - {b} = {a - b}");

            float floatA = float.Parse(num1); // 문자열을 실수로 변환
            float floatB = float.Parse(num2); // 문자열을 실수로 변환

            Console.WriteLine($"{floatA} + {floatB} = {floatA + floatB}");
            Console.WriteLine($"{floatA} - {floatB} = {floatA - floatB}");*/

            //Write("Input First Number : ");
            //int day = int.Parse(ReadLine()); // 콘솔에서 한 줄 입력 받기

            // using Syste;
            // Console.ReadLine() : 콘솔에서 한 줄 입력 받기

            // using static System.Console;
            // ReadLine() : 콘솔에서 한 줄 입력 받기

/*            System.Console.Write("Input Second Number : ");

            switch (day)
            {
                case 1:
                    WriteLine("Monday");
                    break;
                case 2:
                    WriteLine("Tuesday");
                    break;
                case 3:
                    WriteLine("Wednesday");
                    break;
                case 4:
                    WriteLine("Thursday");
                    break;
                case 5:
                    WriteLine("Friday");
                    break;
                case 6:
                    WriteLine("Saturday");
                    break;
                case 7:
                    WriteLine("Sunday");
                    break;
                default:
                    WriteLine("Invalid day.");
                    break;
            }*/


            Console.Write("Input ItemID : ");
            int itemID = int.Parse(Console.ReadLine());

            ItemParse itemParse = ItemParse.ItemType;

            int itemtype = itemID / (int)itemParse;
            int weapontype = itemID % (int)itemParse;

            Console.WriteLine($"ItemType: {Enum.Parse<ItemType>(itemtype.ToString())}, WeaponType: {Enum.Parse<WeaponType>(weapontype.ToString())}");


            /*switch (itemID)
            {
                case (int)ItemType.Weapon:
                    WriteLine("This is a Weapon.");
                    break;
                case (int)ItemType.Armor:
                    WriteLine("This is an Armor.");
                    break;
                case (int)ItemType.Potion:
                    WriteLine("This is a Potion.");
                    break;
                case (int)ItemType.Accessory:
                    WriteLine("This is an Accessory.");
                    break;
                default:
                    WriteLine("Invalid ItemID.");
                    break;
            }*/

            /*ItemType itemType = Enum.Parse<ItemType>(Console.ReadLine());

            switch(itemType)
            {
                case ItemType.Weapon:
                    WriteLine("This is a Weapon.");
                    break;
                case ItemType.Armor:
                    WriteLine("This is an Armor.");
                    break;
                case ItemType.Potion:
                    WriteLine("This is a Potion.");
                    break;
                case ItemType.Accessory:
                    WriteLine("This is an Accessory.");
                    break;
                default:
                    WriteLine("Invalid ItemID.");
                    break;
            }*/

        }
    }
}
