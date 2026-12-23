using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Text;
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

namespace Yungman_Pr11_Var4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Коллекция для ListBox (история сохранений)
        private ObservableCollection<SavedNoteInfo> history = new ObservableCollection<SavedNoteInfo>();
        public MainWindow()
        {
            InitializeComponent();
            LbxHistory.ItemsSource = history;
        }
        // Вспомогательный класс для отображения в ListBox
        public class SavedNoteInfo
        {
            public string FileName { get; set; }
            public string FilePath { get; set; }
            public DateTime SaveTime { get; set; }
        }

        // --- ОБРАБОТЧИК СОБЫТИЙ (UI Logic) ---

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string text = TxtInput.Text;

            // Проверка данных
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Введите текст заметки!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Диалог выбора файла
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Text files (*.txt)|*.txt";
            saveDialog.DefaultExt = ".txt";

            if (saveDialog.ShowDialog() == true)
            {
                // Подтверждение перезаписи, если файл существует
                if (File.Exists(saveDialog.FileName))
                {
                    var result = MessageBox.Show(
                        $"Файл \"{System.IO.Path.GetFileName(saveDialog.FileName)}\" уже существует. Перезаписать?",
                        "Подтверждение",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result != MessageBoxResult.Yes)
                        return;
                }

                try
                {
                    // Используем Фасад для выполнения всей работы
                    NoteSaveFacade facade = new NoteSaveFacade();

                    // Получаем состояние чекбоксов
                    bool doRemoveSpaces = ChkRemoveSpaces.IsChecked == true;
                    bool doAddDate = ChkAddDate.IsChecked == true;

                    facade.SaveNote(text, doRemoveSpaces, doAddDate, saveDialog.FileName);

                    // Добавляем в историю (ListBox)
                    history.Add(new SavedNoteInfo
                    {
                        FileName = System.IO.Path.GetFileName(saveDialog.FileName),
                        FilePath = saveDialog.FileName, 
                        SaveTime = DateTime.Now
                    });

                    MessageBox.Show("Заметка успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void LbxHistory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Если ничего не выбрано — выходим
            if (LbxHistory.SelectedItem is not SavedNoteInfo note)
                return;

            // проверка на файл ещё существует
            if (!File.Exists(note.FilePath))
            {
                MessageBox.Show("Файл не найден. Возможно, он был удалён.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Читаем содержимое и показываем в поле ввода
            try
            {
                TxtInput.Text = File.ReadAllText(note.FilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть файл: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}