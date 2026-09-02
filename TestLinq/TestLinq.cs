using System;
using static System.Console;
using System.Collections.Generic;
using System.Linq;

public class TestLinq
{
    public static void Main(string[] args)
    {
        // LINQ(Language Integrated Query)는 컬렉션 데이터를 쿼리하는 강력하고 간결한 방법을 제공합니다.
        // SQL과 비슷한 문법을 사용하면서도 C# 언어 안에 통합되어 있어 코드가 깔끔하고 이해하기 쉬워집니다.
        // LINQ를 사용하면 배열, 리스트, 딕셔너리 등 다양한 컬렉션에 대해 필터링, 정렬, 그룹화, 집계 등의 작업을 쉽게 수행할 수 있습니다.

        // Where() : 조건에 맞는 요소를 필터링합니다.
        // Select() : 각 요소를 변환합니다.
        // GroupBy() : 요소를 특정 키를 기준으로 그룹화합니다.
        // OrderBy() : 요소를 오름차순으로 정렬합니다.
        // OrderByDescending() : 요소를 내림차순으로 정렬합니다.
        // ThenBy() : 첫 번째 정렬 기준으로 정렬된 요소를 두 번째 기준으로 추가 정렬합니다.
        // Average() : 숫자 컬렉션의 평균을 계산합니다.
        // Count() : 컬렉션의 요소 개수를 계산합니다.
        // SelectMany() : 다중 컬렉션을 단일 컬렉션으로 평탄화합니다.
        // ToList() : IEnumerable<T>를 List<T>로 변환합니다.
        // ToArray() : IEnumerable<T>를 T[] 배열로 변환합니다.
        // Join() : 두 컬렉션을 특정 키를 기준으로 결합합니다.

        ///////////////////////////////////////////////////////////////////////////////////////

        var numbers = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // Where()를 사용하여 짝수만 필터링합니다.
        // x : numbers 배열의 각 요소를 나타내는 변수입니다.
        var evenNumbers = numbers.Where(x => x % 2 == 0);

        foreach (var num in evenNumbers)
        {
            Write(num + " "); // 출력: 2, 4, 6, 8, 10
        }
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////

        // Select()를 사용하여 각 요소를 제곱합니다.
        // x : numbers 배열의 각 요소를 나타내는 변수입니다.
        var squaredNumbers = numbers.Select(x => x * x);

        foreach (var num in squaredNumbers)
        {
            Write(num + " "); // 출력: 1, 4, 9, 16, 25, 36, 49, 64, 81, 100
        }
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////

        // Where()와 Select()를 함께 사용하여 홀수만 필터링하고 제곱합니다.
        var oddSquaredNumbers = numbers.Where(x => x % 2 == 1).Select(x => x * x);

        foreach (var num in oddSquaredNumbers)
        {
            Write(num + " "); // 출력: 1, 9, 25, 49, 81
        }
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // GroupBy()를 사용하여 숫자를 짝수와 홀수로 그룹화합니다.

        var groupedNumbers = numbers.GroupBy(x => x % 2 == 0 ? "Even" : "Odd");

        foreach (var group in groupedNumbers)
        {
            WriteLine($"{group.Key}: {string.Join(", ", group)}");
            // 출력:
            // Odd: 1, 3, 5, 7, 9
            // Even: 2, 4, 6, 8, 10
        }
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // OrderBy()를 사용하여 숫자를 오름차순으로 정렬합니다.
        var orderedNumbers = numbers.OrderBy(x => x);

        foreach (var num in orderedNumbers)
        {
            Write(num + " "); // 출력: 1, 2, 3, 4, 5, 6, 7, 8, 9, 10
        }
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // OrderByDescending()를 사용하여 숫자를 내림차순으로 정렬합니다.
        var orderedDescendingNumbers = numbers.OrderByDescending(x => x);

        foreach (var num in orderedDescendingNumbers)
        {
            Write(num + " "); // 출력: 10, 9, 8, 7, 6, 5, 4, 3, 2, 1
        }
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // Count()를 사용하여 짝수의 개수를 계산합니다.
        var evenCount = numbers.Count(x => x % 2 == 0);

        var allCount = numbers.Count();

        WriteLine($"짝수의 개수: {evenCount}"); // 출력: 짝수의 개수: 5
        WriteLine($"전체 요소의 개수: {allCount}"); // 출력: 전체 요소의 개수: 10
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // Average()를 사용하여 숫자의 평균을 계산합니다.
        var averageAll = numbers.Average();
        //var average = numbers.Average(x => x % 2 == 0 ? x : 0);

        var averageEven = numbers.Where(x => x % 2 == 0).Average();

        WriteLine($"숫자의 평균: {averageAll}"); // 출력: 숫자의 평균: 5.5
        WriteLine($"짝수의 평균: {averageEven}"); // 출력: 짝수의 평균: 6
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        var sum = numbers.Sum();
        var sumEven = numbers.Where(x => x % 2 == 0).Sum();

        WriteLine($"숫자의 합: {sum}"); // 출력: 숫자의 합: 55
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////

        // Any()를 사용하여 컬렉션에 조건을 만족하는 요소가 있는지 확인합니다.
        // true를 반환하면 조건을 만족하는 요소가 하나 이상 있다는 의미입니다.
        var hasEven = numbers.Any(x => x % 2 == 0);
        WriteLine($"짝수가 있는가? {hasEven}"); // 출력: 짝수가 있는가? True
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // All()를 사용하여 컬렉션의 모든 요소가 조건을 만족하는지 확인합니다.
        // true를 반환하면 모든 요소가 조건을 만족한다는 의미입니다.
        var allEven = numbers.All(x => x % 2 == 0);
        WriteLine($"모든 숫자가 짝수인가? {allEven}"); // 출력: 모든 숫자가 짝수인가? False
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // First()를 사용하여 조건을 만족하는 첫 번째 요소를 가져옵니다.
        var firstEven = numbers.First(x => x % 2 == 0);
        WriteLine($"첫 번째 짝수: {firstEven}"); // 출력: 첫 번째 짝수: 2
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // Last()를 사용하여 조건을 만족하는 마지막 요소를 가져옵니다.
        var lastEven = numbers.Last(x => x % 2 == 0);
        WriteLine($"마지막 짝수: {lastEven}"); // 출력: 마지막 짝수: 10
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // Distinct()를 사용하여 중복된 요소를 제거합니다.
        var numbersWithDuplicates = new int[] { 1, 2, 2, 3, 4, 4, 5 };

        // Count() : 배열의 요소 개수를 반환합니다.
        WriteLine("Count -> " + numbersWithDuplicates.Count());        

        var distinctNumbers = numbersWithDuplicates.Distinct();
        WriteLine("Distinct -> " + distinctNumbers.Count()); // 출력: Distinct -> 5
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // Max() , Min()를 사용하여 컬렉션의 최대값과 최소값을 가져옵니다.
        var maxNumber = numbers.Max();
        var minNumber = numbers.Min();
        WriteLine("Max -> " + maxNumber); // 출력: Max -> 10
        WriteLine("Min -> " + minNumber); // 출력: Min -> 1
        WriteLine("\n");

        ///////////////////////////////////////////////////////////////////////////////////////
        ///

        // Join()를 사용하여 두 컬렉션을 특정 키를 기준으로 결합합니다.
        var people = new[]
        {
            new { Id = 1, Name = "Alice" },
            new { Id = 2, Name = "Bob" },
            new { Id = 3, Name = "Charlie" }
        };

        var orders = new[]
        {
            new { PersonId = 1, Product = "Book" },
            new { PersonId = 2, Product = "Pen" },
            new { PersonId = 1, Product = "Notebook" }
        };

        // Join() 메서드를 사용하여 people 컬렉션과 orders 컬렉션을 결합합니다.
        // orders 컬렉션의 PersonId와 people 컬렉션의 Id를 기준으로 결합하며,
        // 결합된 결과는 익명 타입으로 생성됩니다.
        var personOrders = people.Join(
            orders,
            person => person.Id, // people 컬렉션의 키
            order => order.PersonId, // orders 컬렉션의 키
            (person, order) => new { person.Name, order.Product } // 결합된 결과
        );

        foreach (var po in personOrders)
        {
            WriteLine($"{po.Name} ordered {po.Product}");
            // 출력:
            // Alice ordered Book
            // Alice ordered Notebook
            // Bob ordered Pen
        }
        WriteLine("\n");

        //////////////////////////////////////////////////////////////////////////////////////
        ///

        // LINQ 쿼리 구문과 메서드 구문 비교
        var results_Query = from num in numbers
                      where num > 3
                      orderby num
                      select num;

        var results_Method = numbers.Where(num => num > 3).OrderBy(num => num);


        //////////////////////////////////////////////////////////////////////////////////////
        ///

        // ToList()를 사용하여 IEnumerable<T>를 List<T>로 변환합니다.
        // ToArray()를 사용하여 IEnumerable<T>를 T[] 배열로 변환합니다.

        var results = results_Query.ToList();

        foreach (var num in results)
        {
            Write(num + " "); // 출력: 4, 5, 6, 7, 8, 9, 10
        }

        WriteLine("\n");

        var resultsArray = results_Method.ToArray();

        foreach (var num in resultsArray)
        {
            Write(num + " "); // 출력: 4, 5, 6, 7, 8, 9, 10
        }
        WriteLine("\n");

        var tempList = oddSquaredNumbers = numbers.Where(x => x % 2 == 1).Select(x => x * x).ToList();

        foreach (var num in tempList)
        {
            Write(num + " "); // 출력: 1, 9, 25, 49, 81
        } 
        WriteLine("\n");

        //////////////////////////////////////////////////////////////////////////////////////
        ///

        // ThenBy()를 사용하여 첫 번째 정렬 기준으로 정렬된 요소를 두 번째 기준으로 추가 정렬합니다.
        var peopleWithAge = new[]
        {
            new { Name = "Alice", Age = 30 },
            new { Name = "Bob", Age = 25 },
            new { Name = "Charlie", Age = 30 },
            new { Name = "David", Age = 25 }
        };

        var orderedPeople = peopleWithAge
            .OrderBy(p => p.Age) // 첫 번째 기준: 나이 오름차순
            .ThenBy(p => p.Name); // 두 번째 기준: 이름 오름차순
    }
}