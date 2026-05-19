using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace zadanie_2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            txtInput.Text = "abc 123 def / GHI 789 jkl";
        }

        // Получить массив строк
        private string[] GetArray()
        {
            return txtInput.Text.Split(' ');
        }

        // А)
        private void TaskA_Click(object sender, RoutedEventArgs e)
        {
            //находим все цифры
            var digits = GetArray().SelectMany(s => s)
                                   .Where(c => char.IsDigit(c));

            txtResult.Text = $"Найдено цифр: {digits.Count()}\n" +
                            $"Цифры: {string.Join(", ", digits)}";
        }

        // Б) 
        private void TaskB_Click(object sender, RoutedEventArgs e)
        {
            var result = GetArray().TakeWhile(s => !s.Contains("/"));

            txtResult.Text = $"Элементы до '/':\n{string.Join("\n", result)}";
        }

        // В)
        private void TaskC_Click(object sender, RoutedEventArgs e)
        {
            var arr = GetArray();
            int index = Array.FindIndex(arr, s => s.Contains("/"));

            if (index >= 0)
            {
                var result = arr.Skip(index + 1)
                               .Select(s => SwapCase(s))
                               .ToArray();

                File.WriteAllLines("result.txt", result);

                txtResult.Text = $"Элементы после '/':\n{string.Join("\n", result)}\n\n" +
                                $"Файл сохранен: result.txt";
            }
            else
            {
                txtResult.Text = "Символ '/' не найден";
            }
        }

        // Меняем регистр букв
        private string SwapCase(string str)
        {
            char[] chars = str.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (char.IsUpper(chars[i]))
                    chars[i] = char.ToLower(chars[i]);
                else if (char.IsLower(chars[i]))
                    chars[i] = char.ToUpper(chars[i]);
            }
            return new string(chars);
        }
    }
}