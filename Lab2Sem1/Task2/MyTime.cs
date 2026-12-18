using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    class MyTime
    {
        public int Hour { get; }
        public int Minute { get; }
        public int Second { get; }

        const int SecPerDay = 24 * 60 * 60;

        public MyTime(int h, int m, int s)
        {
            int totalSeconds = h * 3600 + m * 60 + s;

            totalSeconds %= SecPerDay;
            if (totalSeconds < 0) totalSeconds += SecPerDay;

            Hour = totalSeconds / 3600;
            Minute = (totalSeconds / 60) % 60;
            Second = totalSeconds % 60;
        }
        public override string ToString()
        {
            return $"{Hour}:{Minute:D2}:{Second:D2}";
        }

        public int TimeSinceMidnight()
        {
            return Hour * 3600 + Minute * 60 + Second;
        }
        public static MyTime TimeSinceMidnight(int t)
        {
            return new MyTime(t / 3600, (t / 60) % 60, t % 60);
        }
        public MyTime AddOneSecond()
        {
            return AddSeconds(1);
        }
        public MyTime AddOneMinute()
        {
            return AddSeconds(60);
        }
        public MyTime AddOneHour()
        {
            return AddSeconds(3600);
        }

        public MyTime AddSeconds(int s)
        {
            return TimeSinceMidnight(TimeSinceMidnight() + s % SecPerDay);
        }
        public int Difference(MyTime other)
        {
            if (other == null) throw new ArgumentNullException("The second time value must not be null");
            return TimeSinceMidnight() - other.TimeSinceMidnight();
        }
        public string WhatLesson()
        {
            int s = TimeSinceMidnight();

            if (s < 8 * 3600)            return "classes haven't started yet";
            if (s < 9 * 3600 + 20 * 60)  return "1st class";
            if (s < 9 * 3600 + 40 * 60)  return "break between 1st and 2nd classes";
            if (s < 11 * 3600)           return "2nd class";
            if (s < 11 * 3600 + 20 * 60) return "break between 2nd and 3rd classes";
            if (s < 12 * 3600 + 40 * 60) return "3rd class";
            if (s < 13 * 3600)           return "break between 3rd and 4th classes";
            if (s < 14 * 3600 + 20 * 60) return "4th class";
            if (s < 14 * 3600 + 40 * 60) return "break between 4th and 5th classes";
            if (s < 16 * 3600)           return "5th class";
            if (s < 16 * 3600 + 10 * 60) return "break between 5th and 6th classes";
            if (s < 17 * 3600 + 30 * 60) return "6th class";

            return "classes have already ended";
        }
        //public override bool Equals(object obj)
        //{
        //    if (obj is not MyTime other)
        //    {
        //        return false;
        //    }

        //    return Hour == other.Hour && Minute == other.Minute && Second == other.Second;
        //}

        //public override int GetHashCode()
        //{
        //    return TimeSinceMidnight();
        //}
    }
}