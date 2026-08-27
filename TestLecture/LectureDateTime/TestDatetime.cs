using System;
using System.Collections.Generic;
using static System.Console;

public class TestDatetime
{
    static void Main(string[] args)
    {
        List<DateTime> list = new List<DateTime>();
        List<TimeSpan> list2 = new List<TimeSpan>();

        DateTime dt = new DateTime();

        dt = DateTime.Now;
        list.Add(dt);

        DateTime minDt = new DateTime();

        minDt = DateTime.MinValue;
        list.Add(minDt);

        DateTime maxDt = new DateTime();

        maxDt = DateTime.MaxValue;
        list.Add(maxDt);

        DateTime today = DateTime.Today;      

        today = today.AddDays(1);

        today = today.AddMonths(1);

        today = today.AddYears( -1 );

        today = today.AddHours( -1 );

        today = today.AddMinutes(1);

        today = today.AddSeconds(1);

        today = today.AddMilliseconds(1);

        list.Add(today);

        string text = "2026-08-26";

        // DateTime.Parse 로 DateTime 으로 변환
        DateTime temp = DateTime.Parse(text);

        string text2 = "1999/11/22";

        if(DateTime.TryParse(text2, out temp))
        {
            list.Add(temp);
        }

        DateTime utc = DateTime.UtcNow;

        list.Add(utc);

        PrintDateTime(list);

        ////////////////////////////////////////////////////////
        ///

        Clear();

        TimeSpan ts = TimeSpan.Zero;

        list2.Add(ts);

        ts = new TimeSpan(2, 30, 11);

        list2.Add(ts);

        ts = TimeSpan.FromSeconds(30);
        list2.Add(ts);

        ts = TimeSpan.FromHours(20);
        list2.Add(ts);

        ts = TimeSpan.FromMinutes(10);        
        list2.Add(ts);

        ts = TimeSpan.FromDays(1);
        list2.Add(ts);

        TimeSpan ts1 = TimeSpan.FromMinutes(12);
        TimeSpan ts2 = TimeSpan.FromSeconds(23);

        list2.Add(ts1 + ts2);
        list2.Add(ts1 - ts2);


        ts = utc - DateTime.Now;
        list2.Add(ts);

        DateTime now1 = DateTime.Now.AddDays(1);
        DateTime now2 = DateTime.Now.AddHours(2);

        list2.Add(now1 - now2);        

        PrintTimeSpan(list2);

        ///////////////////////////////////////////////////////////////
        ///

        Clear();

        TimeSpan cooldown = TimeSpan.FromSeconds(5);

        DateTime lastUseTime = DateTime.Now;

        TimeSpan elapsed = DateTime.Now - lastUseTime;

        while(elapsed < cooldown )
        {
            elapsed = DateTime.Now - lastUseTime;

            TimeSpan remain = cooldown - elapsed;

            WriteLine($"쿨타임 : {remain.TotalSeconds:F1}초");
        }

        WriteLine("스킬 사용 가능");
    }

    static void PrintDateTime(List<DateTime> list)
    {
        foreach(DateTime dt in list)
        {
            WriteLine(dt.ToString());

            WriteLine(dt.DayOfWeek);

            WriteLine(dt.DayOfYear);

            WriteLine(dt.ToString("yyyy년 MM월 dd일 HH시 mm분 ss초"));
        }
    }

    static void PrintTimeSpan(List<TimeSpan> list)
    {
        foreach(TimeSpan dt in list)
        {
            WriteLine();

            WriteLine(dt.ToString());

            WriteLine(dt.TotalDays);

            WriteLine(dt.TotalHours);

            WriteLine(dt.TotalMinutes);

            WriteLine(dt.TotalSeconds);
        }
    }
}