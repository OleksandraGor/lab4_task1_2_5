namespace Task5_Memento
{
    // Редактор — Caretaker, зберігає історію мементо
    // Не знає що всередині мементо — просто зберігає і повертає
    public class TextEditor
    {
        private readonly TextDocument _document = new();
        private readonly Stack<TextMemento> _history = new();

        public TextDocument Document => _document;

        // Зберегти поточний стан перед змінами
        private void SaveState()
        {
            _history.Push(_document.Save());
        }

        // Відмінити останню зміну
        public bool Undo()
        {
            if (_history.Count == 0)
            {
                Console.WriteLine("  Немає змін для скасування.");
                return false;
            }

            TextMemento previous = _history.Pop();
            _document.Restore(previous);
            Console.WriteLine($"  ↩ Відмінено. Відновлено стан від " +
                              $"{previous.GetSavedAt():HH:mm:ss}");
            return true;
        }

        // Методи редагування — кожен зберігає стан перед змінами
        public void Type(string text)
        {
            SaveState();
            _document.SetContent(_document.Content + text);
            Console.WriteLine($"  ✏ Введено: \"{text}\"");
        }

        public void Clear()
        {
            SaveState();
            _document.SetContent("");
            Console.WriteLine("  🗑 Текст очищено.");
        }

        public void ChangeFont(string family, int size)
        {
            SaveState();
            _document.SetFont(family, size);
            Console.WriteLine($"  🔤 Шрифт змінено на {family} {size}pt");
        }

        public void ReplaceContent(string newContent)
        {
            SaveState();
            _document.SetContent(newContent);
            Console.WriteLine($"  📝 Текст замінено.");
        }

        public int HistoryCount => _history.Count;

        public void PrintDocument()
        {
            Console.WriteLine("  ── Поточний стан документа ──");
            _document.Print();
            Console.WriteLine($"  Збережених станів в історії: {_history.Count}");
        }
    }
}
