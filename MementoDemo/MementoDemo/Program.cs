using System;
using System.Collections.Generic;

namespace MementoDemo
{
    class TextDocument
    {
        private string content = "";

        public void Write(string text)
        {
            content += text;
        }

        public void DeleteLast(int chars)
        {
            if (chars > content.Length)
                chars = content.Length;
            content = content.Substring(0, content.Length - chars);
        }

        public string GetContent() => content;

        public void SetContent(string content)
        {
            this.content = content;
        }

        public Memento Save()
        {
            return new Memento(content);
        }

        public void Restore(Memento memento)
        {
            content = memento.GetState();
        }
    }

    class Memento
    {
        private string state;
        private DateTime timestamp;

        public Memento(string state)
        {
            this.state = state;
            this.timestamp = DateTime.Now;
        }

        public string GetState() => state;
        public DateTime GetTimestamp() => timestamp;
    }

    class TextEditor
    {
        private TextDocument document = new TextDocument();
        private Stack<Memento> history = new Stack<Memento>();
        private Stack<Memento> redoStack = new Stack<Memento>();

        public void Write(string text)
        {
            history.Push(document.Save());
            redoStack.Clear(); 
            document.Write(text);
            Console.WriteLine($"Написано: \"{text}\"");
        }

        public void Delete(int chars)
        {
            history.Push(document.Save());
            redoStack.Clear();
            document.DeleteLast(chars);
            Console.WriteLine($"Видалено {chars} символ(ів)");
        }

        public void Undo()
        {
            if (history.Count > 0)
            {
                Memento previous = history.Pop();
                redoStack.Push(document.Save());
                document.Restore(previous);
                Console.WriteLine($"Скасовано. Текст: \"{document.GetContent()}\"");
            }
            else
            {
                Console.WriteLine("Немає дій для скасування");
            }
        }

        public void Redo()
        {
            if (redoStack.Count > 0)
            {
                Memento next = redoStack.Pop();
                history.Push(document.Save());
                document.Restore(next);
                Console.WriteLine($"Повернуто. Текст: \"{document.GetContent()}\"");
            }
            else
            {
                Console.WriteLine("⚠Немає дій для повторення");
            }
        }

        public void Print()
        {
            Console.WriteLine($"Поточний текст: \"{document.GetContent()}\"");
        }

        public void ShowHistory()
        {
            Console.WriteLine($"Історія збережених станів: {history.Count} записів");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ЗАВДАННЯ 5: МЕМЕНТО (ТЕКСТОВИЙ РЕДАКТОР)\n");

            var editor = new TextEditor();

            Console.WriteLine("Початковий стан");
            editor.Print();

            Console.WriteLine("\nНаписання тексту");
            editor.Write("Привіт ");
            editor.Write("світ!");
            editor.Print();

            Console.WriteLine("\nДодаємо ще текст");
            editor.Write(" Як справи?");
            editor.Print();

            Console.WriteLine("\nСкасування (Undo)");
            editor.Undo();
            editor.Print();

            Console.WriteLine("\nСкасування ще раз");
            editor.Undo();
            editor.Print();

            Console.WriteLine("\nПовернення (Redo)");
            editor.Redo();
            editor.Print();

            Console.WriteLine("\nВидалення символів");
            editor.Delete(6);
            editor.Print();

            Console.WriteLine("\nСкасування видалення");
            editor.Undo();
            editor.Print();

            Console.WriteLine("\nІсторія змін");
            editor.ShowHistory();

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}