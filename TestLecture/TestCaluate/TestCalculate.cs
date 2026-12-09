using System;
using static System.Console;

public class TestCalculate
{
    static void Main(string[] args)
    {
        Write("Input First Number : ");
        string num1 = ReadLine(); // 콘솔에서 한 줄 입력 받기

        // 입력된 string이 null 이거나 빈 문자열인지 확인
        if (string.IsNullOrEmpty(num1))
        {
            WriteLine("Invalid input. Please enter a valid number.");
            return;
        }

        int firstNumber;

        // 문자열이 정수형으로 변환해서 firstNumber에 저장, 변환 실패 시 오류 메시지 출력
        if (int.TryParse(num1, out firstNumber) == false)
        {
            WriteLine("Invalid input. Please enter a valid number.");
            return;
        }
    }
}

