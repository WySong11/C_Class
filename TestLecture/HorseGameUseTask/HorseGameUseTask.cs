using System;
using System.Collections.Generic;
using System.Linq;

// Task, async, await를 사용하기 위한 네임스페이스
using System.Threading.Tasks;

namespace HorseGameUseTask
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


        // async Main
        //
        // Task를 기다리기 위해 Main에도 async를 사용합니다.
        static async Task Main(string[] args)
        {
            // 경기장의 전체 길이
            int trackLength = 100;


            // 참가할 말 생성
            List<HorseClass> horses = new List<HorseClass>
            {
                new HorseClass("말1"),
                new HorseClass("말2"),
                new HorseClass("말3"),
                new HorseClass("말4")
            };


            // 실행 중인 Task들을 저장할 List
            List<Task> tasks = new List<Task>();


            Console.WriteLine("=== 말 달리기 경기 시작 ===");
            Console.WriteLine();


            // 말마다 Task 실행
            foreach (var horse in horses)
            {
                /*
                 * RunHorseAsync()는 Task를 반환합니다.
                 *
                 * Thread 버전에서는
                 *
                 * Thread t = new Thread(...);
                 * t.Start();
                 *
                 * 를 사용했다면,
                 *
                 * Task 버전에서는
                 *
                 * Task task = RunHorseAsync(...);
                 *
                 * 형태로 실행합니다.
                 */

                Task task = RunHorseAsync(
                    horse,
                    trackLength);


                // 실행 중인 Task 저장
                tasks.Add(task);
            }


            /*
             * 모든 Task가 끝날 때까지 기다립니다.
             *
             * Thread 버전:
             *
             * foreach(Thread t in threads)
             * {
             *     t.Join();
             * }
             *
             *
             * Task 버전:
             *
             * await Task.WhenAll(tasks);
             */

            await Task.WhenAll(tasks);


            // 모든 말이 결승선을 통과한 이후 실행
            Console.WriteLine();

            Console.WriteLine("=== 경기 종료 ===");

            Console.WriteLine();


            // Rank 순으로 정렬
            var result = horses
                .OrderBy(h => h.Rank)
                .ToList();


            // 최종 결과 출력
            foreach (var horse in result)
            {
                Console.WriteLine(
                    $"{horse.Rank}등 : {horse.Name} | " +
                    $"거리 : {horse.Position} | " +
                    $"출발 : {horse.StartTime:HH:mm:ss.fff} | " +
                    $"도착 : {horse.EndTime:HH:mm:ss.fff} | " +
                    $"기록 : {horse.GetTime():mm\\:ss\\.fff}");
            }
        }


        // 말 한 마리가 달리는 동작
        //
        // Thread 버전에서는
        //
        // static void RunHorse(...)
        //
        // 였지만
        //
        // Task 버전에서는
        //
        // static async Task RunHorseAsync(...)
        //
        // 로 변경합니다.
        static async Task RunHorseAsync(
            HorseClass horse,
            int trackLength)
        {
            // 각 말마다 Random 객체 생성
            Random rand =
                new Random(Guid.NewGuid().GetHashCode());


            // 출발 시간
            horse.StartTime = DateTime.Now;


            // 결승선을 통과할 때까지 반복
            while (!horse.Finished)
            {
                // 1 ~ 5 사이의 이동 거리
                int step = rand.Next(1, 6);


                // 말 이동
                horse.Position += step;


                // Console 출력 보호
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


                // 결승선 도착 검사
                if (horse.Position >= trackLength)
                {
                    // 순위 결정 부분은 동시에 접근하면 안되므로
                    // lock으로 보호합니다.
                    lock (consoleLock)
                    {
                        if (!horse.Finished)
                        {
                            // 경기 종료
                            horse.Finished = true;


                            // 도착 시간 기록
                            horse.EndTime = DateTime.Now;


                            // 순위 저장
                            horse.Rank = nextRank;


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


                /*
                 * Thread 버전
                 *
                 * Thread.Sleep(rand.Next(100, 300));
                 *
                 *
                 * Task 버전
                 *
                 * await Task.Delay(rand.Next(100, 300));
                 *
                 *
                 * 가장 중요한 차이입니다.
                 *
                 * Thread.Sleep()
                 * → 현재 Thread 자체를 멈춤
                 *
                 * Task.Delay()
                 * → Thread를 붙잡고 있지 않고
                 *   일정 시간이 지나면 작업을 이어서 실행
                 */

                await Task.Delay(
                    rand.Next(100, 300));
            }
        }
    }
}