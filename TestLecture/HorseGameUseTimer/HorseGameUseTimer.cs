using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;

namespace HorseGameUseTimer
{
    class HorseGameUseTimer
    {
        // 현재까지 결승선을 통과한 말의 수입니다.
        private static int finishedCount = 0;

        static void Main(string[] args)
        {
            // 경기장의 전체 길이입니다.
            int trackLength = 100;

            // 경기에 참가할 말들을 생성합니다.
            List<HorseClass> horses = new List<HorseClass>
            {
                new HorseClass("말1"),
                new HorseClass("말2"),
                new HorseClass("말3"),
                new HorseClass("말4")
            };

            Console.WriteLine("=== 말 달리기 경기 시작 ===");
            Console.WriteLine();

            // 모든 말의 Timer를 시작합니다.
            foreach (HorseClass horse in horses)
            {
                StartHorse(
                    horse,
                    trackLength);
            }

            // 모든 말이 결승선에 도착할 때까지 기다립니다.
            //
            // 말이 4마리라면
            //
            // finishedCount = 0
            // finishedCount = 1
            // finishedCount = 2
            // finishedCount = 3
            //
            // 까지는 계속 반복합니다.
            //
            // finishedCount가 4가 되면
            // 조건식이 false가 되어 while문이 끝납니다.
            while (finishedCount < horses.Count)
            {
            }

            // 모든 말이 도착했으므로
            // 최종 결과를 출력합니다.
            EndRace(horses);
        }

        // 말 한 마리의 Timer를 설정하고 시작하는 메서드입니다.
        static void StartHorse(
            HorseClass horse,
            int trackLength)
        {
            horse.StartTime = DateTime.Now;

            // 현재 말이 사용할 Random 객체를 생성합니다.
            Random rand =
                new Random(Guid.NewGuid().GetHashCode());

            // Timer가 자동으로 반복되지 않도록 설정합니다.
            horse.Timer.AutoReset = false;

            // 처음 움직일 시간을 랜덤하게 설정합니다.
            //
            // 100 ~ 299ms
            horse.Timer.Interval =
                rand.Next(100, 300);

            // Timer 시간이 끝났을 때 실행할 내용을 등록합니다.
            horse.Timer.Elapsed += (sender, e) =>
            {
                RunHorse(
                    horse,
                    trackLength,
                    rand);
            };

            // Timer를 시작합니다.
            horse.Timer.Start();
        }

        // 말 한 마리를 한 번 이동시키는 메서드입니다.
        static void RunHorse(
            HorseClass horse,
            int trackLength,
            Random rand)
        {
            // 이미 결승선에 도착했다면
            // 더 이상 이동하지 않습니다.
            if (horse.Finished)
            {
                return;
            }

            // 이번에 이동할 거리를 랜덤하게 결정합니다.
            //
            // 1 ~ 5
            int step =
                rand.Next(1, 6);

            // 현재 위치에 이동 거리를 더합니다.
            horse.Position += step;

            // 화면에는 최대 100까지만 표시합니다.
            //
            // 예:
            //
            // Position = 103
            // trackLength = 100
            //
            // currentPosition = 100
            int currentPosition =
                Math.Min(
                    horse.Position,
                    trackLength);

            // 현재 말의 이동 상황을 출력합니다.
            Console.WriteLine(
                $"{horse.Name} 전진 +{step}, " +
                $"현재 거리 {currentPosition}/{trackLength}");

            // 결승선에 도착했는지 확인합니다.
            if (horse.Position >= trackLength)
            {
                horse.EndTime = DateTime.Now;

                // 결승선에 도착했다고 표시합니다.
                horse.Finished = true;

                // 도착한 말의 수를 1 증가시킵니다.
                finishedCount++;

                // 도착한 순서를 Rank로 저장합니다.
                horse.Rank = finishedCount;

                // 결승선 통과 메시지를 출력합니다.
                Console.WriteLine(
                    $"*** {horse.Name} 결승선 통과! " +
                    $"{horse.Rank}등 | " +
                    $"경기 시간 : {horse.GetRaceTime()} ***");

                // 결승선에 도착했으므로
                // 현재 말의 Timer를 정지합니다.
                horse.Timer.Stop();

                // 더 이상 실행하지 않습니다.
                return;
            }

            // 아직 결승선에 도착하지 않았다면
            // 다음 이동 시간을 다시 설정합니다.
            horse.Timer.Interval =
                rand.Next(100, 300);

            // Timer를 다시 시작합니다.
            horse.Timer.Start();
        }

        // 모든 말이 결승선에 도착한 후
        // 최종 결과를 출력하는 메서드입니다.
        static void EndRace(
            List<HorseClass> horses)
        {
            Console.WriteLine();
            Console.WriteLine("=== 경기 종료 ===");
            Console.WriteLine();

            // Rank를 기준으로 오름차순 정렬합니다.
            //
            // 1등
            // 2등
            // 3등
            // 4등
            var result = horses
                .OrderBy(horse => horse.Rank)
                .ToList();

            // 최종 결과를 출력합니다.
            foreach (HorseClass horse in result)
            {
                Console.WriteLine(
                    $"{horse.Rank}등 : {horse.Name} | " +
                    $"거리 : {horse.Position} | " +
                    $"출발 : {horse.StartTime:HH:mm:ss.fff} | " +
                    $"도착 : {horse.EndTime:HH:mm:ss.fff} | " +
                    $"기록 : {horse.GetTime():mm\\:ss\\.fff}");
            }

            Console.WriteLine();
            Console.WriteLine("프로그램을 종료합니다.");
        }
    }

    // 말 한 마리의 정보를 저장하는 클래스입니다.
    class HorseClass
    {
        public string Name { get; set; }
        public int Position { get; set; }
        public bool Finished { get; set; }
        public int Rank { get; set; }

        public System.Timers.Timer Timer { get; set; }

        public DateTime StartTime;
        public DateTime EndTime;

        public HorseClass(string name)
        {
            Name = name;
            Position = 0;
            Finished = false;
            Rank = 0;

            Timer = new System.Timers.Timer();
        }

        public TimeSpan GetTime()
        {
            return EndTime - StartTime;
        }

        // 출발 시간 출력
        public string GetStartTime()
        {
            return StartTime.ToString("HH:mm:ss.fff");
        }

        // 도착 시간 출력
        public string GetEndTime()
        {
            return EndTime.ToString("HH:mm:ss.fff");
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
}