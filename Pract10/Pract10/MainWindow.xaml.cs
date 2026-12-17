using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace Pract10
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<Note> _notes = new ObservableCollection<Note>();

        public MainWindow()
        {
            InitializeComponent();
            NotesListView.ItemsSource = _notes;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Note newNote = new NoteBuilder()
                    .SetTitle(TitleTextBox.Text)
                    .SetContent(ContentTextBox.Text)
                    .SetCategory(CategoryComboBox.Text)
                    .SetTags(TagsTextBox.Text)
                    .Build();

                _notes.Add(newNote);
                ClearForm();
                ShowStatus("Заметка успешно создана с помощью Builder.", isError: false);
            }
            catch (ArgumentException ex)
            {
                ShowStatus(ex.Message, isError: true);
            }
            catch (Exception ex)
            {
                ShowStatus($"Непредвиденная ошибка: {ex.Message}", isError: true);
            }
        }

        private void DuplicateButton_Click(object sender, RoutedEventArgs e)
        {
            if (NotesListView.SelectedItem is not Note selectedNote)
            {
                ShowStatus("Выберите заметку из списка для дублирования.", isError: true);
                return;
            }

            Note clonedNote = selectedNote.Clone();
            _notes.Add(clonedNote);
            NotesListView.SelectedItem = clonedNote;
            ShowStatus("Создана независимая копия заметки (Prototype).", isError: false);
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (NotesListView.SelectedItem is not Note selectedNote)
            {
                ShowStatus("Выберите заметку для редактирования.", isError: true);
                return;
            }

            try
            {
                Note updatedData = new NoteBuilder()
                    .SetTitle(TitleTextBox.Text)
                    .SetContent(ContentTextBox.Text)
                    .SetCategory(CategoryComboBox.Text)
                    .SetTags(TagsTextBox.Text)
                    .Build();

                selectedNote.Title = updatedData.Title;
                selectedNote.Content = updatedData.Content;
                selectedNote.Category = updatedData.Category;
                selectedNote.Tags = updatedData.Tags;

                NotesListView.Items.Refresh();
                ShowStatus("Изменения сохранены.", isError: false);
            }
            catch (ArgumentException ex)
            {
                ShowStatus(ex.Message, isError: true);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (NotesListView.SelectedItem is Note selectedNote)
            {
                _notes.Remove(selectedNote);
                ClearForm();
                ShowStatus("Заметка удалена.", isError: false);
            }
            else
            {
                ShowStatus("Выберите заметку для удаления.", isError: true);
            }
        }

        private void NotesListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (NotesListView.SelectedItem is Note selectedNote)
            {
                TitleTextBox.Text = selectedNote.Title;
                CategoryComboBox.Text = selectedNote.Category;
                TagsTextBox.Text = string.Join(", ", selectedNote.Tags);
                ContentTextBox.Text = selectedNote.Content;
            }
        }

        private void SaveJsonButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json",
                FileName = "notes.json"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var options = new JsonSerializerOptions
                    {
                        WriteIndented = true,
                        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                    };
                    string json = JsonSerializer.Serialize(_notes, options);
                    File.WriteAllText(dialog.FileName, json);
                    ShowStatus("Заметки успешно сохранены в JSON.", isError: false);
                }
                catch (Exception ex)
                {
                    ShowStatus($"Ошибка при сохранении файла: {ex.Message}", isError: true);
                }
            }
        }

        private void LoadJsonButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string json = File.ReadAllText(dialog.FileName);
                    var loadedNotes = JsonSerializer.Deserialize<ObservableCollection<Note>>(json);

                    if (loadedNotes != null)
                    {
                        _notes = loadedNotes;
                        NotesListView.ItemsSource = _notes;
                        ClearForm();
                        ShowStatus($"Загружено заметок: {_notes.Count}.", isError: false);
                    }
                }
                catch (Exception ex)
                {
                    ShowStatus($"Ошибка чтения JSON-файла: {ex.Message}", isError: true);
                }
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e) => ClearForm();

        private void ClearForm()
        {
            NotesListView.SelectedItem = null;
            TitleTextBox.Clear();
            CategoryComboBox.Text = "Общее";
            TagsTextBox.Clear();
            ContentTextBox.Clear();
        }

        private void ShowStatus(string message, bool isError)
        {
            StatusTextBlock.Text = message;
            StatusTextBlock.Foreground = isError ? Brushes.Red : Brushes.DarkGreen;
        }
    }
}