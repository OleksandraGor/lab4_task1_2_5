namespace Task5_Memento
{
    // Мементо — зберігає знімок стану документа
    // Внутрішній клас щоб ніхто ззовні не міг читати стан напряму
    public class TextMemento
    {
        private readonly string _content;
        private readonly string _fontFamily;
        private readonly int    _fontSize;
        private readonly DateTime _savedAt;

        internal TextMemento(string content, string fontFamily, int fontSize)
        {
            _content    = content;
            _fontFamily = fontFamily;
            _fontSize   = fontSize;
            _savedAt    = DateTime.Now;
        }

        // Тільки TextDocument може відновити стан
        internal string   GetContent()    => _content;
        internal string   GetFontFamily() => _fontFamily;
        internal int      GetFontSize()   => _fontSize;
        internal DateTime GetSavedAt()    => _savedAt;
    }

    // Документ — Originator
    public class TextDocument
    {
        public string Content    { get; private set; } = "";
        public string FontFamily { get; private set; } = "Arial";
        public int    FontSize   { get; private set; } = 12;

        // Зберегти поточний стан у Мементо
        public TextMemento Save()
        {
            return new TextMemento(Content, FontFamily, FontSize);
        }

        // Відновити стан із Мементо
        public void Restore(TextMemento memento)
        {
            Content    = memento.GetContent();
            FontFamily = memento.GetFontFamily();
            FontSize   = memento.GetFontSize();
        }

        public void SetContent(string content)   => Content    = content;
        public void SetFont(string family, int size)
        {
            FontFamily = family;
            FontSize   = size;
        }

        public void Print()
        {
            Console.WriteLine($"  Шрифт:   {FontFamily}, {FontSize}pt");
            Console.WriteLine($"  Текст:   \"{Content}\"");
        }
    }
}
