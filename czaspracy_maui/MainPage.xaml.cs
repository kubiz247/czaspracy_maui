using System.Collections.ObjectModel;

namespace czaspracy_maui
{
    public partial class MainPage : ContentPage
    {
        private double _progresValue = 0;
        public ObservableCollection<string> Tasks { get; } = new ObservableCollection<string>();
        public MainPage()
        {
            InitializeComponent();

            Tasks.Add("Spotkanie zespołu 10:00–11:00");
            Tasks.Add("Analiza projektu 12:00–14:00");
            Tasks.Add("Testy funkcjonalne 15:00–16:00");

            TasksList.ItemsSource = Tasks;
        }
        private void OnRegisterBtnClicked(object sender, EventArgs e)
        {
            if (sender == EnterBtn)
            {
                RegisterStart();
            }
            else if (sender == LeaveBtn)
            {
                RegisterEnd();
            }
        }

        private void RegisterStart()
        {
            StartTimeLabel.Text = $"Czas rozpoczęcia: {DateTime.Now:HH:mm}";
            UpdateProgress();
        }

        private void RegisterEnd()
        {
            EndTimeLabel.Text = $"Czas zakończenia: {DateTime.Now:HH:mm}";
            UpdateProgress();
        }

        private async void UpdateProgress()
        {
            _progresValue += 0.1;
            if(_progresValue > 1) _progresValue = 1;

            await AttendanceBar.ProgressTo(_progresValue, 250, Easing.Linear);

            if(_progresValue >= 1)
            {
                AttendanceBar.ProgressColor = Colors.Green;
            }
        }

        public void AddTask(string taskText)
        {
            if (!string.IsNullOrWhiteSpace(taskText))
            {
                Tasks.Add(taskText);
            }
        }
        public bool RemoveTask(string taskText)
        {
            return Tasks.Remove(taskText);
        }
    }
}
