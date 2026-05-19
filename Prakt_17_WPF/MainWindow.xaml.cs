using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace Prakt_17_WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadTextFromFile();
        }

        /// <summary>
        /// Загрузка текста из файла
        /// </summary>
        private void LoadTextFromFile()
        {
            try
            {
                if (File.Exists("test.txt"))
                {
                    txtFileContent.Text = File.ReadAllText("test.txt");
                }
                else
                {
                    txtFileContent.Text = "Слон и моська. Слон повстречал моську и СЛОН.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        /// <summary>
        /// Поиск слова в тексте без учета регистра
        /// </summary>
        private void SearchWord_Click(object sender, RoutedEventArgs e)
        {
            // Получаем текст и слово для поиска
            string text = txtFileContent.Text;
            string searchWord = txtSearchWord.Text;
            if (string.IsNullOrEmpty(searchWord))
            {
                MessageBox.Show("Введите слово для поиска");
                return;
            }

           // убираем знаки препинания
            string[] words = text.Split(new char[] { ' ', '.', ',', '!', '?', ';', ':', '\n', '\r' },
                                        StringSplitOptions.RemoveEmptyEntries);

            // Считаем количество вхождений через LINQ
            int count = words.Count(w => string.Equals(w, searchWord, StringComparison.OrdinalIgnoreCase));
            lblResult.Content = $"Были найдены {count} вхождений поискового запроса \"{searchWord}\"";
        }
    }
}