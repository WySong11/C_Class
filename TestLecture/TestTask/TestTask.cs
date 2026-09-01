using System;
using static System.Console;
using System.Threading.Tasks;
using System.Threading;

public class TestTimer
{
    static void Work()
    {
        Console.WriteLine("작업 시작");

        Console.WriteLine("작업 진행 중...");

        Console.WriteLine("작업 완료");
    }

    /*    public static void Main(string[] args)
        {
            Task task = Task.Run(() =>
            {
                for(int i = 0; i < 5; i++)
                {
                    Work();
                    Task.Delay(1000).Wait(); // 1초 대기
                }
            });

            task.Wait();



            Console.WriteLine("메인 스레드 종료");
        }*/



    /*    static async Task Main()
        {
            await WorkAsync();

            Console.WriteLine("프로그램 종료");
        }

        static async Task WorkAsync()
        {
            Console.WriteLine("작업 시작");
            await Task.Delay(2000); // 2초 대기
            Console.WriteLine("작업 진행 중...");
            await Task.Delay(2000); // 2초 대기
            Console.WriteLine("작업 완료");
        }*/

    //static async Task Main()
    //{
    //    int result = await AddAsynce(10, 20);

    //    Console.WriteLine("프로그램 종료 => " + result);
    //}

    //static async Task<int> AddAsynce(int a, int b)
    //{
    //    await Task.Delay(1000); // 1초 대기
    //    return a + b;
    //}

    //static async Task<string> LoadPlayerDataAsync()
    //{
    //    Console.WriteLine("플레이어 데이터 로딩 시작");

    //    await Task.Delay(2000); // 2초 대기

    //    Console.WriteLine("플레이어 데이터 로딩 완료");

    //    return "Player Data Loaded";
    //}

    //static async Task Main()
    //{
    //    string result = await LoadPlayerDataAsync();
    //    Console.WriteLine(result);
    //    Console.WriteLine("프로그램 종료");
    //}

    static async Task LoadCharacterAsync()
    {
        Console.WriteLine("캐릭터 데이터 로딩 시작");
        await Task.Delay(2000); // 2초 대기
        Console.WriteLine("캐릭터 데이터 로딩 완료");
    }

    static async Task LoadInventoryAsync()
    {
        Console.WriteLine("인벤토리 데이터 로딩 시작");
        await Task.Delay(1000); // 1초 대기
        Console.WriteLine("인벤토리 데이터 로딩 완료");
    }

    static async Task LoadMapAsync()
    {
        Console.WriteLine("맵 데이터 로딩 시작");
        await Task.Delay(3000); // 3초 대기
        Console.WriteLine("맵 데이터 로딩 완료");
    }

    //static async Task Main()
    //{
    //    Task characterTask = LoadCharacterAsync();
    //    Task inventoryTask = LoadInventoryAsync();
    //    Task mapTask = LoadMapAsync();

    //    // 모든 데이터 로딩이 완료될 때까지 대기
    //    await Task.WhenAll(characterTask, inventoryTask, mapTask);
    //    Console.WriteLine("모든 데이터 로딩 완료");
    //}

    //static async Task Main()
    //{
    //    Task characterTask = LoadCharacterAsync();
    //    Task inventoryTask = LoadInventoryAsync();
    //    Task mapTask = LoadMapAsync();

    //    // 가장 먼저 완료되는 작업을 기다림
    //    Task CompletedTask = await Task.WhenAny(characterTask, inventoryTask, mapTask);

    //    Console.WriteLine("작업 완료 => " + CompletedTask.Id);
    //}

    static async Task WorkAsync(CancellationToken token)
    {
        for (int i = 0; i < 10; i++)
        {
            token.ThrowIfCancellationRequested(); // 취소 요청이 있는지 확인

            Console.WriteLine($"작업 진행 중... {i + 1}/10");

            // 1초 대기
            await Task.Delay(1000, token);
        }
    }

    static async Task Main()
    {
        using (CancellationTokenSource cts = new CancellationTokenSource())
        {
            Task workTask = WorkAsync(cts.Token);

            // 3초 후에 작업 취소
            await Task.Delay(3000);

            // 작업 취소 요청
            cts.Cancel();

            try
            {
                await workTask;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("작업이 취소되었습니다.");
            }
        }
    }
}