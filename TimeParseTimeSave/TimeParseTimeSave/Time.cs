using System;
using demo_0002.TimeLib;
namespace TimeParseTimeSave
{
    public class Time
    {
        private uint seconds;
        public Time()
        {
            seconds = 0;
        }
        public Time(uint seconds)
        {
            this.seconds = seconds;
        }
        public Time(int h, int m, int s)
        {
            seconds = (uint)((h * 60 + m) * 60 + s);
        }
        public int Hours
        {
            get
            {
                return (int)seconds / 3600;
            }
        }
        public int Minutes
        {
            get
            {
                return (int)(seconds / 60 % 60);
            }
        }
        public int Seconds
        {
            get
            {
                return (int)(seconds % 60);
            }
        }
        public Time AddTime(Time t1)
        {
            return new Time(this.seconds+t1.seconds);
        }
        public Time AddHours(Time t1)
        {
            this.seconds = this.seconds + (uint)(t1.Hours * 3600);
            return new Time(this.seconds);
        }
        public override string ToString()
        {
            uint hours, minutes, sec = seconds % 60;
            minutes = (seconds / 60) % 60;
            hours = (seconds / 3600);
            return $"{hours:D2}:{minutes:D2}:{sec:D2}";
        }
        
        public static Time Parse(string input)
        {
            string[] parts = input.Split(":");
            int h = int.Parse(parts[0]);
            int m = int.Parse(parts[1]);
            int s = int.Parse(parts[2]);
            return new Time(h, m, s);
        }
    }

}
