using System;
using static System.Console;

public class TestLambda
{
    static void Main(string[] args)
    {
        Action action = OnHello;

        action?.Invoke();

        // 여러줄을 사용할 경우
        Action action1 = () =>
        {
            WriteLine("Hello1~!");
        };

        action1.Invoke();

        // 한 줄만 필요할 때
        Action action2 = () => WriteLine("Hello2~!");

        action2.Invoke();


        Action<int,int> actAdd = (int a, int b) =>
        {
            WriteLine($"{a} + {b} = {a + b}");
        };

        actAdd?.Invoke(1 , 2);

        Func<int, int, int> funcSub = (int a, int b) =>
        {
            WriteLine($"{a} - {b} = {a-b}");

            return a - b;
        };

        int result = funcSub.Invoke(1, 2);


        Console.WriteLine(result);


    }


    static void OnHello()
    {
        WriteLine("Hello~!");
    }
}