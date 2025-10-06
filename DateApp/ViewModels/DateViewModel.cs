// ViewModels/DateViewModel.cs
using System.ComponentModel;
using System.Runtime.CompilerServices;
using DateApp.Models;

namespace DateApp.ViewModels
{
    public class DateViewModel : INotifyPropertyChanged
    {
        private Date _date;

        public string CurrentDate => _date?.ToString() ?? "";
        public string WeekDay => _date?.WeekDay.ToString() ?? "";
        public int DaysInMonth => _date?.DaysInMonth() ?? 0;

        public void SetDate(int day, int month, int year)
        {
            _date = new Date(day, month, year);
            OnPropertyChanged(nameof(CurrentDate));
            OnPropertyChanged(nameof(WeekDay));
            OnPropertyChanged(nameof(DaysInMonth));
        }

        public void AddToDate(int days, int months, int years)
        {
            _date = _date.Add(days, months, years);
            OnPropertyChanged(nameof(CurrentDate));
            OnPropertyChanged(nameof(WeekDay));
            OnPropertyChanged(nameof(DaysInMonth));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
