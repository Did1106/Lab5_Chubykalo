using System;
using System.Linq;
using System.Windows.Forms;

namespace Lab5_Chubykalo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // =========================================================
        // ЗАВДАННЯ 1: Відсоток слів на літеру 'a'
        // =========================================================
        private void btnTask1_Click(object sender, EventArgs e)
        {
            string text = txtInputTask1.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Будь ласка, введіть текст!");
                return;
            }

            // Набір розділових знаків, по яких ми "різатимемо" текст на слова
            char[] punctuation = new char[] { ' ', '.', ',', '!', '?', ';', ':', '\n', '\r', '\t', '-', '—' };

            // Розбиваємо текст на масив слів, видаляючи порожні елементи
            string[] words = text.Split(punctuation, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0)
            {
                lblResultTask1.Text = "Результат: 0 слів у тексті.";
                return;
            }

            int totalWords = words.Length;
            int wordsStartingWithA = 0;

            // Перевіряємо кожне слово
            foreach (string word in words)
            {
                // Перевіряємо на українську 'а' та англійську 'a' (незалежно від регістру)
                if (word.StartsWith("а", StringComparison.OrdinalIgnoreCase) ||
                    word.StartsWith("a", StringComparison.OrdinalIgnoreCase))
                {
                    wordsStartingWithA++;
                }
            }

            // Обчислюємо відсоток: (Слова на 'а' / Всі слова) * 100
            double percentage = (double)wordsStartingWithA / totalWords * 100;

            // Виводимо результат, округлюючи до 2 знаків після коми
            lblResultTask1.Text = $"Результат: {Math.Round(percentage, 2)}%\n" +
                                  $"(Знайдено {wordsStartingWithA} слів на 'а' із {totalWords} загалом)";
        }

        // =========================================================
        // ЗАВДАННЯ 2: Видалити всі символи, що не є літерами
        // =========================================================
        private void btnTask2_Click(object sender, EventArgs e)
        {
            string inputString = txtInputTask2.Text;

            if (string.IsNullOrEmpty(inputString))
            {
                MessageBox.Show("Рядок порожній!");
                return;
            }

            // Використовуємо LINQ: фільтруємо кожен символ 'c' у рядку, залишаючи тільки ті, де char.IsLetter(c) є істиною
            var lettersOnly = inputString.Where(c => char.IsLetter(c)).ToArray();

            // Створюємо новий рядок із відфільтрованого масиву символів
            string cleanString = new string(lettersOnly);

            // Виводимо результат у поле
            txtOutputTask2.Text = cleanString;
        }
    }
}