using MauiApp_07122025.ViewModels;
using MauiApp_07122025.Model;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MauiApp_07122025.ViewModel
{
    internal class MainViewModel : BaseViewModel
    {
        private TaskItem _editingTask;
        public TaskItem EditingTask
        {
            get => _editingTask;
            set => SetProperty(ref _editingTask, value);
        }

        private string _editingText;
        public string EditingText
        {
            get => _editingText;
            set => SetProperty(ref _editingText, value);
        }

        private string _newTaskText;
        public string NewTaskText
        {
            get => _newTaskText;
            set => SetProperty(ref _newTaskText, value);
        }

        public ObservableCollection<TaskItem> Tasks { get; } = new();

        public ICommand AddTaskCommand { get; }
        public ICommand RemoveTaskCommand { get; }
        public ICommand EditTaskCommand { get; }
        public ICommand SaveEditCommand { get; }
        public ICommand CancelEditCommand { get; }

        public MainViewModel()
        {
            AddTaskCommand = new Command<string>(AddTask, (x) => !string.IsNullOrEmpty(x));
            RemoveTaskCommand = new Command<TaskItem>(RemoveTask);
            EditTaskCommand = new Command<TaskItem>(EditTask);
            SaveEditCommand = new Command(SaveEdit);
            CancelEditCommand = new Command(CancelEdit);
        }

        private void AddTask(string newText)
        {
            if (!string.IsNullOrEmpty(newText))
            {
                Tasks.Add(new TaskItem { Text = newText });
                NewTaskText = string.Empty;
            }
        }

        private void RemoveTask(TaskItem task)
        {
            if (task != null)
            {
                Tasks.Remove(task);
            }
        }

        private void EditTask(TaskItem task)
        {
            if (task != null)
            {
                foreach (var t in Tasks)
                {
                    t.IsEditing = false;
                }

                task.IsEditing = true;
                EditingTask = task;
                EditingText = task.Text;
            }
        }

        private void SaveEdit()
        {
            if (EditingTask != null && !string.IsNullOrEmpty(EditingText))
            {
                EditingTask.Text = EditingText;
                EditingTask.IsEditing = false;
                EditingTask = null;
                EditingText = string.Empty;
            }
        }

        private void CancelEdit()
        {
            if (EditingTask != null)
            {
                EditingTask.IsEditing = false;
            }
            EditingTask = null;
            EditingText = string.Empty;
        }
    }
}