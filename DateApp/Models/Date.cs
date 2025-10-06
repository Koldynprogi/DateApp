// Models/Date.cs
using System;

namespace DateApp.Models
{
    public class Date
    {
        public int Day { get; private set; }
        public int Month { get; private set; }
        public int Year { get; private set; }

        public WeekDay WeekDay => (WeekDay)new DateTime(Year, Month, Day).DayOfWeek;

        public Date(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;

            if (!IsValid())
                throw new ArgumentException("Неверная дата");
        }

        public int DaysInMonth()
        {
            return DateTime.DaysInMonth(Year, Month);
        }

        public bool IsValid()
        {
            try
            {
                _ = new DateTime(Year, Month, Day);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Date Add(int days, int months, int years)
        {
            try
            {
                var dt = new DateTime(Year, Month, Day);
                dt = dt.AddYears(years).AddMonths(months).AddDays(days);
                return new Date(dt.Day, dt.Month, dt.Year);
            }
            catch
            {
                throw new ArgumentException("Ошибка при добавлении к дате");
            }
        }

        public override string ToString()
        {
            return $"{Day:00}.{Month:00}.{Year}";
        }
    }
}
