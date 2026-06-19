using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace TableStudents
{
    public partial class MainWindow : Window
    {
        public class Student : INotifyPropertyChanged
        {
            private string _name;
            private int _score;
            public string Name
            {
                get => _name;
                set
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
            public int Score
            {
                get => _score;
                set
                {
                    _score = value;
                    OnPropertyChanged(nameof(Score));
                }
            }
            public double AverageScore { get; set; } 

            public event PropertyChangedEventHandler PropertyChanged;
            protected void OnPropertyChanged(string propertyName) =>
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private ObservableCollection<Student> _students;
        public MainWindow()
        {
            InitializeComponent();
            _students = new ObservableCollection<Student>
            {
                new Student { Name = "А", Score = 5, AverageScore = 5 },
                new Student { Name = "Б", Score = 4, AverageScore = 3.30 },
                new Student { Name = "В", Score = 3, AverageScore = 2 },
                new Student { Name = "Г", Score = 2, AverageScore = 4.2 },
                new Student { Name = "Д", Score = 1, AverageScore = 0.6 }
            };
            StudentsGrid.ItemsSource = _students;
            foreach (var student in _students)
            {
                student.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(Student.Score))
                        UpdateGroupAverage();
                };
            }
            UpdateGroupAverage();
        }
        private void UpdateGroupAverage()
        {
            if (_students == null || _students.Count == 0)
            {
                GroupAverageText.Text = "0.00";
                return;
            }
            double sum = 0;
            int count = 0;
            foreach (var student in _students)
            {
                sum += student.AverageScore; 
                count++;
            }
            double avg = sum / count;
            GroupAverageText.Text = avg.ToString("F2", CultureInfo.InvariantCulture);
        }
        private void StudentsGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            UpdateGroupAverage();
        }
    }
}