using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreLab
{
    public partial class Form1 : Form
    {
        DBWorker dBWorker = null;
        private string currentDbName = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            if (dBWorker == null || currentDbName != tbDBName.Text)
            {
                currentDbName = tbDBName.Text;
                dBWorker = new DBWorker(currentDbName);

                // Получаем текст из основных полей (textBox1, textBox2, textBox3)
                string text = GetTextFromInput();
                string[] words = SplitTextIntoWords(text);

                if (words.Length == 0)
                {
                    MessageBox.Show("Введите текст для сохранения");
                    return;
                }

                // Преобразуем в object[] для передачи в initDB_sqlite
                object[] wordObjects = new object[words.Length];
                Array.Copy(words, wordObjects, words.Length);


                dBWorker.initDB_sqlite(wordObjects);
                dBWorker.SaveWordsToTable(words);

                // Очищаем
                ClearInputFields();

                MessageBox.Show($"База данных создана!");
            }
            else
            {
                MessageBox.Show($"{tbDBName.Text} уже создан");
            }
        }

        // Кнопка для добавления нового текста
        private void btnAddText_Click(object sender, EventArgs e)
        {
            if (dBWorker == null)
            {
                MessageBox.Show("Сначала создайте базу данных");
                return;
            }

            // Получаем новый текст
            string newText = GetTextFromInput();
            if (!string.IsNullOrWhiteSpace(newText))
            {
                // Разбиваем новый текст
                string[] newWords = SplitTextIntoWords(newText);

                if (newWords.Length == 0)
                {
                    MessageBox.Show("Введите текст для добавления");
                    return;
                }

                // БД с новыми колонками
                object[] wordObjects = new object[newWords.Length];
                Array.Copy(newWords, wordObjects, newWords.Length);

                dBWorker = new DBWorker(currentDbName);
                dBWorker.initDB_sqlite(wordObjects);

                // Сохраняем новые слова в таблицу
                dBWorker.SaveWordsToTable(newWords);

                // Очищаем
                ClearInputFields();

                MessageBox.Show($"Добавлено!");
            }
            else
            {
                MessageBox.Show("Введите текст в поля для ввода");
            }
        }

        // Получает текст из основных полей ввода
        private string GetTextFromInput()
        {
            return $"{textBox1.Text} {textBox2.Text} {textBox3.Text}";
        }

        // Очищает поля ввода
        private void ClearInputFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private string[] SplitTextIntoWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new string[0];

            return text.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '\t', '\n', '\r' },
                            StringSplitOptions.RemoveEmptyEntries);
        }
    }
}