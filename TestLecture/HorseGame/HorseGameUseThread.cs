
//////////////////////////////////////////////////////////////////////////////////////////////////////////////

/*
class Horse
{
    // TODO: 말 이름을 Name 에 저장해 보세요.
    // TODO: Position, Finished, Rank 를 적절한 초기값으로 설정해 보세요.
}

class Program
{
    // 콘솔 출력이 서로 섞이지 않도록 잠그는 용도
    private static readonly object consoleLock = new object();

    // 결승선 도착 순서 계산용
    private static int nextRank = 1;

    static void Main(string[] args)
    {
        int trackLength = 100; // 결승선 거리

        // TODO: 말 이름을 바꿔 보거나 개수를 바꿔 보세요.
        List<Horse> horses = new List<Horse>
        {
            new Horse("말1"),
            new Horse("말2"),
            new Horse("말3"),
            new Horse("말4")
        };

        List<Thread> threads = new List<Thread>();

        Console.WriteLine("=== 말 달리기 경기 시작 ===");

        // TODO: 각 말을 위해 스레드를 만들고 RunHorse 메서드를 실행하도록 해 보세요.
        foreach (var horse in horses)
        {

        }

        // TODO: 모든 말 스레드가 끝날 때까지 기다려 보세요.
        foreach (var t in threads)
        {

        }

        Console.WriteLine();
        Console.WriteLine("=== 경기 종료 ===");
        Console.WriteLine();

        // TODO: Rank 기준으로 정렬해서 결과를 출력해 보세요.
        //var result = ;

        foreach (var horse in result)
        {
            Console.WriteLine($"{horse.Rank}등: {horse.Name} (거리 {horse.Position})");
        }

        Console.WriteLine();
        Console.WriteLine("아무 키나 누르면 종료됩니다.");
        Console.ReadKey();
    }

    static void RunHorse(Horse horse, int trackLength)
    {
        // 각 스레드마다 다른 시드로 Random 생성
        Random rand = new Random(Guid.NewGuid().GetHashCode());

        while (!horse.Finished)
        {
            // TODO: 1~5 사이의 랜덤 이동량을 생성해서 step 변수에 넣어 보세요.
            int step = ;

            // TODO: step 만큼 말을 전진시키는 코드를 작성해 보세요.
            horse.Position = ;

            // TODO: lock 을 사용해서 콘솔 출력을 한 번에 출력되도록 보호해 보세요.
            lock (consoleLock)
            {
                int clampedPos = Math.Min(horse.Position, trackLength);
                Console.WriteLine($"{horse.Name} 전진 +{step}, 현재 거리 {clampedPos}/{trackLength}");
            }

            // TODO: 결승선에 도착했는지 확인하고 Rank 를 지정해 보세요.
            if (horse.Position >= trackLength)
            {
                lock (consoleLock)
                {

                }

                break;
            }

            // TODO: Random 을 사용해서 0.1초에서 0.3초 사이로 잠깐 쉬게 해 보세요.
            int sleepMs = ;
        }
    }
}

*/
//////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System;

// Thread 클래스를 사용하기 위한 네임스페이스
// 최신 .NET 프로젝트에서는 암시적 using 때문에 생략 가능한 경우도 있습니다.
using System.Threading;

// List<T>를 사용하기 위한 네임스페이스
using System.Collections.Generic;

// OrderBy() 같은 LINQ 기능을 사용하기 위한 네임스페이스
using System.Linq;

// 이 프로그램에서 사용할 namespace입니다.
// 같은 이름의 클래스나 변수들이 다른 프로그램과 충돌하지 않도록 묶어주는 역할을 합니다.
namespace HorseGameUseThread
{
    // 말 한 마리의 정보를 저장하기 위한 클래스입니다.
    class HorseClass
    {
        // 말의 이름을 저장합니다.
        // 예: "말1", "말2"
        public string Name;

        // 현재 말이 이동한 거리를 저장합니다.
        // 처음에는 0에서 시작합니다.
        public int Position;

        // 말이 결승선을 통과했는지 저장합니다.
        // false : 아직 경기 중
        // true  : 결승선 통과
        public bool Finished;

        // 말의 최종 순위를 저장합니다.
        // 1이면 1등, 2이면 2등입니다.
        public int Rank;

        public DateTime StartTime;
        public DateTime EndTime;

        // HorseClass 객체를 생성할 때 호출되는 생성자입니다.
        //
        // 예:
        // new HorseClass("말1");
        //
        // 위 코드가 실행되면 name에는 "말1"이 전달됩니다.
        public HorseClass(string name)
        {
            // 전달받은 말 이름을 Name 변수에 저장합니다.
            Name = name;

            // 처음에는 이동 거리가 0입니다.
            Position = 0;

            // 아직 결승선을 통과하지 않았기 때문에 false입니다.
            Finished = false;

            // 아직 순위가 결정되지 않았기 때문에 0입니다.
            Rank = 0;
        }

        public string GetStartTime()
        {
            return StartTime.ToString("HH:mm:ss.fff");
        }

        // 도착 시간 출력
        public string GetEndTime()
        {
            return EndTime.ToString("HH:mm:ss.fff");
        }

        public TimeSpan GetTime()
        {
            return EndTime - StartTime;
        }

        // 경기 시간 출력
        public string GetRaceTime()
        {
            TimeSpan time = GetTime();

            return $"{(int)time.TotalMinutes:00}:" +
                   $"{time.Seconds:00}." +
                   $"{time.Milliseconds:000}";
        }
    }


    // 실제 말 달리기 게임을 실행하는 클래스입니다.
    class HorseGameUseThread
    {
        // 여러 Thread가 동시에 Console.WriteLine()을 실행하면
        // 출력 내용이 서로 섞일 수 있습니다.
        //
        // 그래서 Console 출력 구간을 잠그기 위한 객체를 하나 만듭니다.
        //
        // readonly:
        // 한 번 만들어진 객체를 다른 객체로 변경하지 못하게 합니다.
        //
        // static:
        // 모든 Thread가 같은 consoleLock 객체를 사용하도록 합니다.
        private static readonly object consoleLock = new object();


        // 다음으로 결승선을 통과하는 말이 받을 순위입니다.
        //
        // 처음 결승선을 통과한 말 → 1등
        // 다음 말 → 2등
        // 다음 말 → 3등
        private static int nextRank = 1;


        // 프로그램이 시작될 때 가장 먼저 실행되는 메서드입니다.
        static void Main(string[] args)
        {
            // 트랙의 전체 길이입니다.
            //
            // 모든 말은 Position이 100 이상이 되면
            // 결승선을 통과한 것으로 처리합니다.
            int trackLength = 100;


            // HorseClass 객체 여러 개를 저장하기 위한 List입니다.
            List<HorseClass> horses = new List<HorseClass>
            {
                // 첫 번째 말 생성
                new HorseClass("말1"),

                // 두 번째 말 생성
                new HorseClass("말2"),

                // 세 번째 말 생성
                new HorseClass("말3"),

                // 네 번째 말 생성
                new HorseClass("말4")
            };


            // 생성한 Thread들을 저장하기 위한 List입니다.
            //
            // 나중에 모든 Thread가 끝날 때까지 기다리기 위해
            // Thread 객체들을 List에 저장합니다.
            List<Thread> threads = new List<Thread>();


            // 경기 시작 메시지를 출력합니다.
            Console.WriteLine("=== 말 달리기 경기 시작 ===");


            // horses 리스트에 들어있는 말을
            // 하나씩 꺼내서 반복합니다.
            //
            // 첫 번째 반복 → 말1
            // 두 번째 반복 → 말2
            // 세 번째 반복 → 말3
            // 네 번째 반복 → 말4
            foreach (var horse in horses)
            {
                // 새로운 Thread를 생성합니다.
                //
                // () => RunHorse(horse, trackLength)
                //
                // 이것은 람다식입니다.
                //
                // 쉽게 생각하면:
                //
                // "이 Thread가 시작되면
                //  RunHorse(horse, trackLength)를 실행해라"
                //
                // 라는 의미입니다.
                Thread t =
                    new Thread(() => RunHorse(horse, trackLength));


                // Thread 실행을 시작합니다.
                //
                // 여기서 중요한 점:
                //
                // t.Start()를 실행하면
                // Main Thread가 RunHorse()가 끝날 때까지 기다리지 않습니다.
                //
                // 별도의 Thread에서 RunHorse()가 실행됩니다.
                t.Start();


                // 생성한 Thread를 threads List에 저장합니다.
                //
                // 나중에 Join()을 사용해서
                // 모든 Thread가 끝날 때까지 기다리기 위함입니다.
                threads.Add(t);
            }


            // 위에서 생성했던 Thread들을
            // 하나씩 가져옵니다.
            foreach (var t in threads)
            {
                // Join()은 해당 Thread가 끝날 때까지
                // 현재 Thread(Main Thread)를 기다리게 합니다.
                //
                // 쉽게 말하면:
                //
                // "이 말이 경기를 끝낼 때까지 기다려"
                //
                // 라는 의미입니다.
                t.Join();
            }


            // 위 foreach문을 모두 빠져나왔다는 것은
            // 모든 말의 Thread가 종료되었다는 의미입니다.
            //
            // 즉, 모든 말이 결승선을 통과했습니다.


            // 한 줄을 비웁니다.
            Console.WriteLine();

            // 경기 종료 메시지 출력
            Console.WriteLine("=== 경기 종료 ===");

            // 다시 한 줄을 비웁니다.
            Console.WriteLine();


            // horses 리스트를 Rank 기준으로 정렬합니다.
            //
            // OrderBy(h => h.Rank)
            //
            // 의미:
            //
            // "각 말의 Rank 값을 기준으로
            //  작은 값부터 정렬해라"
            //
            // 예:
            //
            // 말1 Rank = 3
            // 말2 Rank = 1
            // 말3 Rank = 4
            // 말4 Rank = 2
            //
            // 정렬 결과:
            //
            // 말2
            // 말4
            // 말1
            // 말3
            var result = horses
                .OrderBy(h => h.Rank)
                .ToList();


            // 정렬된 결과를 하나씩 가져옵니다.
            foreach (var horse in result)
            {
                // 최종 순위를 출력합니다.
                //
                // $"" 문자열은 문자열 보간법입니다.
                //
                // {horse.Rank}
                // {horse.Name}
                // {horse.Position}
                //
                // 부분에 실제 값이 들어갑니다.
                Console.WriteLine(
                    $"{horse.Rank}등 : {horse.Name} | " +
                    $"거리 : {horse.Position} | " +
                    $"출발 : {horse.StartTime:HH:mm:ss.fff} | " +
                    $"도착 : {horse.EndTime:HH:mm:ss.fff} | " +
                    $"기록 : {horse.GetTime():mm\\:ss\\.fff}");
            }


            // Main() 메서드가 여기까지 실행되고 종료되면
            // 프로그램도 종료됩니다.
        }


        // 말 한 마리가 달리는 동작을 담당하는 메서드입니다.
        //
        // 각 말은 서로 다른 Thread에서
        // 이 메서드를 실행하게 됩니다.
        //
        // horse:
        // 어떤 말이 달릴 것인지
        //
        // trackLength:
        // 결승선까지의 거리
        static void RunHorse(HorseClass horse, int trackLength)
        {
            // 랜덤한 이동 거리를 만들기 위한 Random 객체입니다.
            //
            // 각 Thread마다 Random 객체를 따로 생성합니다.
            //
            // Guid.NewGuid()
            // → 매번 새로운 고유 값을 생성합니다.
            //
            // GetHashCode()
            // → 그 값을 int 숫자로 변환하여 Random의 시드로 사용합니다.
            //
            // 이렇게 하는 이유는
            // 여러 Thread가 비슷한 시간에 Random을 생성했을 때
            // 같은 랜덤 패턴이 발생하는 것을 줄이기 위해서입니다.
            Random rand = new Random(Guid.NewGuid().GetHashCode());

            // 말이 달리기 시작한 시간을 기록합니다.
            horse.StartTime = DateTime.Now;

            // 말이 아직 결승선을 통과하지 않았다면
            // 계속 반복합니다.
            //
            // horse.Finished == false 동안 반복
            while (!horse.Finished)
            {
                // 말이 이번에 이동할 거리를 랜덤하게 결정합니다.
                //
                // Next(1, 6)
                //
                // 1 이상 6 미만
                //
                // 따라서 가능한 값은:
                //
                // 1, 2, 3, 4, 5
                int step = rand.Next(1, 6);


                // 현재 위치에 이동 거리를 더합니다.
                //
                // 예:
                //
                // 현재 Position = 20
                // step = 4
                //
                // 결과:
                // Position = 24
                horse.Position += step;


                // Console 출력을 하기 전에
                // consoleLock 객체를 잠급니다.
                //
                // 여러 Thread가 동시에 이 영역에 들어올 수 없습니다.
                //
                // 한 Thread가 lock 안에서 작업 중이라면
                // 다른 Thread들은 밖에서 기다립니다.
                lock (consoleLock)
                {
                    // 말이 결승선을 조금 넘어갈 수도 있습니다.
                    //
                    // 예:
                    //
                    // Position = 98
                    // step = 5
                    //
                    // Position = 103
                    //
                    // 하지만 화면에는
                    //
                    // 103 / 100
                    //
                    // 대신
                    //
                    // 100 / 100
                    //
                    // 으로 보여주기 위해 Math.Min()을 사용합니다.
                    int clampedPos = Math.Min(
                        horse.Position,
                        trackLength);


                    // 현재 말의 이동 정보를 출력합니다.
                    //
                    // 예:
                    //
                    // 말1 전진 +4, 현재 거리 28/100
                    Console.WriteLine(
                        $"{horse.Name} 전진 +{step}, 현재 거리 {clampedPos}/{trackLength}");
                }


                // 현재 말의 위치가
                // 결승선 거리 이상인지 검사합니다.
                if (horse.Position >= trackLength)
                {
                    // 여러 말이 거의 동시에 결승선을 통과할 수 있습니다.
                    //
                    // 따라서 순위를 결정하는 부분도
                    // lock으로 보호합니다.
                    lock (consoleLock)
                    {
                        // 아직 이 말의 Finished가 false인 경우에만
                        // 순위를 지정합니다.
                        //
                        // 중복으로 순위를 지정하는 것을 방지합니다.
                        if (!horse.Finished)
                        {
                            // 이제 이 말은 경기를 끝냈습니다.
                            horse.Finished = true;

                            horse.EndTime = DateTime.Now;


                            // 현재 nextRank 값을
                            // 이 말의 순위로 저장합니다.
                            //
                            // 처음 들어온 말:
                            // nextRank = 1
                            // → Rank = 1
                            //
                            // 다음 말:
                            // nextRank = 2
                            // → Rank = 2
                            horse.Rank = nextRank;


                            // 다음 결승선 통과 말이 받을
                            // 순위를 1 증가시킵니다.
                            nextRank++;


                            // 결승선 통과 결과를 출력합니다.
                            //
                            // 예:
                            //
                            // *** 말3 결승선 통과! 현재 1등 ***
                            Console.WriteLine(
                                $"*** {horse.Name} 결승선 통과! " +
                                $"{horse.Rank}등 | " +
                                $"경기 시간 : {horse.GetRaceTime()} ***");
                        }
                    }


                    // 결승선을 통과했기 때문에
                    // while 반복문을 종료합니다.
                    break;
                }


                // 현재 Thread를 잠시 멈춥니다.
                //
                // rand.Next(100, 300)
                //
                // 100ms 이상 ~ 300ms 미만 동안 랜덤하게 대기합니다.
                //
                // 약 0.1초 ~ 0.3초입니다.
                //
                // 말마다 대기 시간이 다르기 때문에
                // 실제 경주처럼 서로 다른 속도로 움직이는 것처럼 보입니다.
                Thread.Sleep(rand.Next(100, 300));
            }
        }
    }
}