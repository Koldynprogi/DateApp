// MainWindow.xaml.cs
using System;
using System.Windows;
using DateApp.ViewModels;

namespace DateApp
{
    public partial class MainWindow : Window
    {
        private DateViewModel viewModel = new DateViewModel();

        public MainWindow()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        private void SetDate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int day = int.Parse(DayBox.Text);
                int month = int.Parse(MonthBox.Text);
                int year = int.Parse(YearBox.Text);
                viewModel.SetDate(day, month, year);
                UpdateDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void AddDate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int days = int.TryParse(AddDaysBox.Text, out var d) ? d : 0;
                int months = int.TryParse(AddMonthsBox.Text, out var m) ? m : 0;
                int years = int.TryParse(AddYearsBox.Text, out var y) ? y : 0;
                viewModel.AddToDate(days, months, years);
                UpdateDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void UpdateDisplay()
        {
            ResultText.Text = $"Дата: {viewModel.CurrentDate}, День недели: {viewModel.WeekDay}, Дней в месяце: {viewModel.DaysInMonth}";
        }
    }
}
