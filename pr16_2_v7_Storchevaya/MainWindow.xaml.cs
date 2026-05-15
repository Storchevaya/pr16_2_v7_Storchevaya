using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace pr16_2_v7_Storchevaya
{
    public partial class MainWindow : Window
    {
        public class Student
        {
            public string Surname { get; set; }
            public string Group { get; set; }
            public string Subject { get; set; }
            public int Grade { get; set; }
            public double AverageGrade { get; set; }
            public double AdmissionPercent { get; set; }
            public string AdmissionStatus { get; set; }
        }

        private List<Student> allStudents = new List<Student>();

        public MainWindow()
        {
            InitializeComponent();
            FilterComboBox.SelectedIndex = 0;
        }

        private void GradeTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }

        private void AddStudent_Click(object sender, RoutedEventArgs e)
        {
            string surname = SurnameTextBox.Text.Trim();
            string group = (GroupComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            string subject = SubjectTextBox.Text.Trim();

            if (string.IsNullOrEmpty(surname) || string.IsNullOrEmpty(subject) ||
                string.IsNullOrEmpty(GradeTextBox.Text) || string.IsNullOrEmpty(group))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(GradeTextBox.Text, out int grade) || grade < 2 || grade > 5)
            {
                MessageBox.Show("Оценка должна быть числом от 2 до 5!", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var studentInAnotherGroup = allStudents.FirstOrDefault(s => s.Surname == surname && s.Group != group);

            if (studentInAnotherGroup != null)
            {
                MessageBox.Show($"Студент {surname} уже числится в группе {studentInAnotherGroup.Group}!\n" +
                                "Один студент не может быть в двух группах одновременно.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var existing = allStudents.FirstOrDefault(s => s.Surname == surname && s.Subject == subject);
            if (existing != null)
            {
                existing.Group = group;
                existing.Grade = grade;
            }
            else
            {
                allStudents.Add(new Student
                {
                    Surname = surname,
                    Group = group,
                    Subject = subject,
                    Grade = grade
                });
            }

            RefreshDataGrid();
            ClearInputFields();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshDataGrid();
        }

        private void SortSurname_Click(object sender, RoutedEventArgs e)
        {
            allStudents = allStudents.OrderBy(s => s.Surname).ThenBy(s => s.Subject).ToList();
            RefreshDataGrid();
        }

        private void SortGroup_Click(object sender, RoutedEventArgs e)
        {
            allStudents = allStudents.OrderBy(s => s.Group).ThenBy(s => s.Surname).ToList();
            RefreshDataGrid();
        }

        private void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsDataGrid.SelectedItem is Student selected)
            {
                var original = allStudents.FirstOrDefault(s =>
                    s.Surname == selected.Surname && s.Subject == selected.Subject);

                if (original != null)
                {
                    allStudents.Remove(original);
                    RefreshDataGrid();
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления!", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void RefreshDataGrid()
        {
            string filterGroup = (FilterComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            IEnumerable<Student> filtered = allStudents;

            if (filterGroup != "Все" && !string.IsNullOrEmpty(filterGroup))
            {
                filtered = allStudents.Where(s => s.Group == filterGroup);
            }
            var displayList = new List<Student>();
            foreach (var student in filtered)
            {
                double avg = allStudents.Where(s => s.Surname == student.Surname).Average(s => s.Grade);
                double percent = avg / 5.0 * 100;
                string status;
                if (avg < 3)
                    status = "Не допущен";
                else if (percent < 60)
                    status = "Не допущен";
                else
                    status = "Допущен";

                displayList.Add(new Student
                {
                    Surname = student.Surname,
                    Group = student.Group,
                    Subject = student.Subject,
                    Grade = student.Grade,
                    AverageGrade = avg,
                    AdmissionPercent = percent,
                    AdmissionStatus = status
                });
            }

            StudentsDataGrid.ItemsSource = null;
            StudentsDataGrid.ItemsSource = displayList;
        }

        private void StudentsDataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item is Student student)
            {
                if (student.AverageGrade > 4)
                    e.Row.Background = new SolidColorBrush(Colors.LightGreen);
                else if (student.AverageGrade >= 3)
                    e.Row.Background = new SolidColorBrush(Colors.Yellow);
                else
                    e.Row.Background = new SolidColorBrush(Colors.Salmon);
            }
        }
        private void SurnameTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
        }
        private void SubjectTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c));
        }

        private void ClearInputFields()
        {
            SurnameTextBox.Clear();
            SubjectTextBox.Clear();
            GradeTextBox.Clear();
        }
    }
}