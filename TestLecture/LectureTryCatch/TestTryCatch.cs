using System;
using System.IO;

public class TestTryCatch
{
    public static void Main(string[] args)
    {
        // Complier 에서 Error 를 발생
        //int r = 10 / 0; // 0으로 나누기 예외 발생

        // 실행 중에 Error 를 발생
        //int number = int.Parse("abc");

        try
        {
            // 예외를 발생시키는 코드
            //int result = 10 / int.Parse("0");

            //int number = int.Parse("abc");

            int[] numbers = new int[3] { 1, 2, 3 };

            // 배열 범위를 벗어난 인덱스에 접근
            Console.WriteLine(numbers[5]);
        }
        // 0으로 나누기 예외 처리
        // 10 / 0 과 같이 0으로 나누면 DivideByZeroException 발생
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("0으로 나눌 수 없습니다.");
        }
        // 잘못된 형식의 입력 예외 처리
        // FormatException 은 int.Parse("abc") 와 같은 잘못된 형식의 입력에서 발생
        catch (FormatException ex)
        {
            Console.WriteLine("잘못된 형식의 입력입니다.");
        }
        // 인덱스 범위를 벗어난 배열 접근 예외 처리
        // 배열의 길이가 3인데 numbers[5]와 같이 접근하면 IndexOutOfRangeException 발생
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine("배열의 범위를 벗어난 인덱스에 접근했습니다.");
        }
        // 숫자가 너무 커서 오버플로우가 발생하는 예외 처리
        // 예를 들어 int.MaxValue + 1 과 같이 int 범위를 벗어난 연산에서 발생
        catch (OverflowException ex)
        {
            Console.WriteLine("숫자가 너무 커서 오버플로우가 발생했습니다.");
        }
        // null 값이 전달되는 경우 발생하는 예외 처리
        // 예를 들어 null 값을 int.Parse(null)과 같이 전달하면 ArgumentNullException 발생
        catch (ArgumentNullException ex)
        {
            Console.WriteLine("null 값이 전달되었습니다.");
        }

        // null 참조에 접근하려고 할 때 발생하는 예외 처리
        // 예를 들어 null 객체의 메서드를 호출하려고 하면 NullReferenceException 발생
        catch (NullReferenceException ex)
        {
            Console.WriteLine("null 참조에 접근하려고 했습니다.");
        }

        // 잘못된 작업이 수행될 때 발생하는 예외 처리
        // 예를 들어 컬렉션이 비어있는데 First() 메서드를 호출하면 InvalidOperationException 발생
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("잘못된 작업이 수행되었습니다.");
        }

        // 잘못된 형식으로 캐스팅하려고 할 때 발생하는 예외 처리
        // 예를 들어 object obj = "Hello"; int num = (int)obj; 와 같이 잘못된 형식으로 캐스팅하면 InvalidCastException 발생
        catch (InvalidCastException ex)
        {
            Console.WriteLine("잘못된 형식으로 캐스팅하려고 했습니다.");
        }

        // 권한이 없는 작업을 수행하려고 할 때 발생하는 예외 처리
        // 예를 들어 파일에 쓰기 권한이 없는 경우 UnauthorizedAccessException 발생
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("권한이 없는 작업을 수행하려고 했습니다.");
        }

        // 메모리가 부족할 때 발생하는 예외 처리
        // 예를 들어 큰 배열을 할당하려고 할 때 OutOfMemoryException 발생
        catch (OutOfMemoryException ex)
        {
            Console.WriteLine("메모리가 부족합니다.");
        }

        // 입출력 작업 중 문제가 발생할 때 발생하는 예외 처리
        // 예를 들어 파일을 읽거나 쓸 때 IOException 발생
        catch (IOException ex)
        {
            Console.WriteLine("입출력 작업 중 문제가 발생했습니다.");
        }

        // 그 외의 모든 예외 처리
        catch (Exception ex)
        {
            Console.WriteLine("알 수 없는 오류가 발생했습니다.");
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("프로그램이 종료됩니다.");
        }
    }
}
