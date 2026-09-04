using System;
using System.Collections.Generic;
using System.Linq;

// Task, async, await를 사용하기 위한 네임스페이스
using System.Threading.Tasks;

namespace HorseGameUseTaskFile
{
    // 말 한 마리의 정보를 저장하는 클래스
    class HorseClass
    {
        // 말 이름
        public string Name;

        // 현재 이동 거리
        public int Position;

        // 결승선 통과 여부
        public bool Finished;

        // 최종 순위
        public int Rank;

        // 출발 시간
        public DateTime StartTime;

        // 도착 시간
        public DateTime EndTime;


        public HorseClass(string name)
        {
            Name = name;

            Position = 0;

            Finished = false;

            Rank = 0;
        }


        // 경기 소요 시간
        public TimeSpan GetTime()
        {
            return EndTime - StartTime;
        }


        // 출발 시간 문자열
        public string GetStartTime()
        {
            return StartTime.ToString("HH:mm:ss.fff");
        }


        // 도착 시간 문자열
        public string GetEndTime()
        {
            return EndTime.ToString("HH:mm:ss.fff");
        }


        // 경기 시간 문자열
        public string GetRaceTime()
        {
            TimeSpan time = GetTime();

            return $"{(int)time.TotalMinutes:00}:" +
                   $"{time.Seconds:00}." +
                   $"{time.Milliseconds:000}";
        }
    }


    class HorseGameUseTask
    {
        // 여러 Task가 동시에 Console에 출력하지 못하도록
        // 출력 구간을 보호하기 위한 lock 객체
        private static readonly object consoleLock = new object();


        // 다음 결승선 통과 말이 받을 순위
        private static int nextRank = 1;


        // 프로그램 시작
        static async Task Main(string[] args)
        {
            // 프로그램 종료 여부
            bool programRunning = true;


            // 프로그램 전체 반복
            while (programRunning)
            {
                // -----------------------------------------
                // 1. 새로운 경기 시작
                // -----------------------------------------

                await StartRaceAsync();


                // -----------------------------------------
                // 2. 경기 종료 후 메뉴
                // -----------------------------------------

                bool menuRunning = true;


                while (menuRunning)
                {
                    Console.WriteLine();

                    Console.WriteLine(
                        "==============================");

                    Console.WriteLine(
                        "1. 다시 시작하기");

                    Console.WriteLine(
                        "2. 기록 보기");

                    Console.WriteLine(
                        "3. 종료");

                    Console.WriteLine(
                        "==============================");

                    Console.Write("선택 : ");


                    string input =
                        Console.ReadLine();


                    // -------------------------------------
                    // 1. 다시 시작하기
                    // -------------------------------------
                    if (input == "1")
                    {
                        Console.Clear();

                        Console.WriteLine(
                            "새로운 경기를 시작합니다.");

                        Console.WriteLine();


                        // 현재 메뉴 반복 종료
                        //
                        // 바깥 while 문으로 돌아가서
                        // 새로운 경기를 시작합니다.
                        menuRunning = false;
                    }


                    // -------------------------------------
                    // 2. 기록 보기
                    // -------------------------------------
                    else if (input == "2")
                    {
                        Console.Clear();


                        Console.WriteLine(
                            "===== 저장된 경기 기록 =====");


                        // FileManager에서
                        // 저장된 History 파일을 읽어옵니다.
                        await FileManager.LoadHistoryAsync();


                        Console.WriteLine();

                        Console.WriteLine(
                            "계속하려면 아무 키나 누르세요.");


                        Console.ReadKey();


                        Console.Clear();
                    }


                    // -------------------------------------
                    // 3. 종료
                    // -------------------------------------
                    else if (input == "3")
                    {
                        Console.WriteLine();

                        Console.WriteLine(
                            "프로그램을 종료합니다.");


                        // 안쪽 메뉴 반복 종료
                        menuRunning = false;


                        // 바깥 프로그램 반복도 종료
                        programRunning = false;
                    }


                    // -------------------------------------
                    // 잘못된 입력
                    // -------------------------------------
                    else
                    {
                        Console.WriteLine();

                        Console.WriteLine(
                            "1, 2, 3 중 하나를 입력해주세요.");
                    }
                }
            }
        }


        // =============================================
        // 경기 한 판 실행
        // =============================================
        static async Task StartRaceAsync()
        {
            // 새로운 경기를 시작할 때
            // 순위를 다시 1등부터 시작해야 합니다.
            nextRank = 1;


            // 경기장의 전체 길이
            int trackLength = 100;


            // -----------------------------------------
            // 새로운 말 생성
            //
            // 다시 시작할 때마다 새로운 HorseClass를
            // 생성해야 Position, Finished, Rank 등이
            // 초기 상태로 돌아갑니다.
            // -----------------------------------------

            List<HorseClass> horses =
                new List<HorseClass>
                {
                    new HorseClass("말1"),
                    new HorseClass("말2"),
                    new HorseClass("말3"),
                    new HorseClass("말4")
                };


            // 실행 중인 Task들을 저장할 List
            List<Task> tasks =
                new List<Task>();


            Console.WriteLine(
                "=== 말 달리기 경기 시작 ===");

            Console.WriteLine();


            // -----------------------------------------
            // 말마다 Task 실행
            // -----------------------------------------

            foreach (var horse in horses)
            {
                Task task =
                    RunHorseAsync(
                        horse,
                        trackLength);


                // 실행 중인 Task 저장
                tasks.Add(task);
            }


            // -----------------------------------------
            // 모든 말의 Task가 끝날 때까지 기다립니다.
            // -----------------------------------------

            await Task.WhenAll(tasks);


            // -----------------------------------------
            // 모든 말이 결승선을 통과한 이후 실행
            // -----------------------------------------

            Console.WriteLine();

            Console.WriteLine(
                "=== 경기 종료 ===");

            Console.WriteLine();


            // -----------------------------------------
            // Rank 순으로 정렬
            // -----------------------------------------

            var result =
                horses
                    .OrderBy(h => h.Rank)
                    .ToList();


            // -----------------------------------------
            // 최종 결과 출력
            // -----------------------------------------

            Console.WriteLine(
                "========== 최종 결과 ==========");


            foreach (var horse in result)
            {
                Console.WriteLine(
                    $"{horse.Rank}등 : {horse.Name} | " +
                    $"거리 : {horse.Position} | " +
                    $"출발 : {horse.StartTime:HH:mm:ss.fff} | " +
                    $"도착 : {horse.EndTime:HH:mm:ss.fff} | " +
                    $"기록 : {horse.GetTime():mm\\:ss\\.fff}");
            }


            // -----------------------------------------
            // 경기 결과 파일에 저장
            // -----------------------------------------

            await FileManager.SaveRaceResultAsync(
                horses);
        }


        // =============================================
        // 말 한 마리가 달리는 동작
        // =============================================
        static async Task RunHorseAsync(
            HorseClass horse,
            int trackLength)
        {
            // 각 말마다 Random 객체 생성
            Random rand =
                new Random(
                    Guid.NewGuid().GetHashCode());


            // 출발 시간
            horse.StartTime =
                DateTime.Now;


            // 결승선을 통과할 때까지 반복
            while (!horse.Finished)
            {
                // 1 ~ 5 사이의 이동 거리
                int step =
                    rand.Next(
                        1,
                        6);


                // 말 이동
                horse.Position +=
                    step;


                // -------------------------------------
                // Console 출력 보호
                // -------------------------------------

                lock (consoleLock)
                {
                    int clampedPos =
                        Math.Min(
                            horse.Position,
                            trackLength);


                    Console.WriteLine(
                        $"{horse.Name} 전진 +{step}, " +
                        $"현재 거리 {clampedPos}/{trackLength}");
                }


                // -------------------------------------
                // 결승선 도착 검사
                // -------------------------------------

                if (horse.Position >= trackLength)
                {
                    // 순위 결정 부분은
                    // 동시에 접근하면 안 되므로
                    // lock으로 보호합니다.
                    lock (consoleLock)
                    {
                        if (!horse.Finished)
                        {
                            // 경기 종료
                            horse.Finished = true;


                            // 도착 시간 기록
                            horse.EndTime =
                                DateTime.Now;


                            // 순위 저장
                            horse.Rank =
                                nextRank;


                            // 다음 순위 증가
                            nextRank++;


                            Console.WriteLine(
                                $"*** {horse.Name} 결승선 통과! " +
                                $"{horse.Rank}등 | " +
                                $"경기 시간 : {horse.GetRaceTime()} ***");
                        }
                    }


                    // while 종료
                    break;
                }


                // -------------------------------------
                // 일정 시간 대기
                // -------------------------------------

                await Task.Delay(
                    rand.Next(
                        100,
                        300));
            }
        }
    }
}
