using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace LightHTML_Observer
{
    class Logger
    {
        public void Log(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[LOG] {message}");
            Console.ResetColor();
        }

        public void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[ERROR] {message}");
            Console.ResetColor();
        }

        public void Warn(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"[WARN] {message}");
            Console.ResetColor();
        }
    }

    class FileWriter
    {
        public void Write(string text)
        {
            File.AppendAllText("log.txt", text);
        }

        public void WriteLine(string text)
        {
            File.AppendAllText("log.txt", text + Environment.NewLine);
        }
    }

    interface ILogger
    {
        void Log(string message);
        void Error(string message);
        void Warn(string message);
    }

    class FileLoggerAdapter : ILogger
    {
        private FileWriter _fileWriter;

        public FileLoggerAdapter(FileWriter fileWriter)
        {
            _fileWriter = fileWriter;
        }

        public void Log(string message)
        {
            _fileWriter.WriteLine($"[LOG] {message}");
        }

        public void Error(string message)
        {
            _fileWriter.WriteLine($"[ERROR] {message}");
        }

        public void Warn(string message)
        {
            _fileWriter.WriteLine($"[WARN] {message}");
        }
    }

    abstract class Hero
    {
        public string Name { get; set; }
        public abstract string GetDescription();
    }

    class Warrior : Hero
    {
        public Warrior() => Name = "Warrior";
        public override string GetDescription() => Name;
    }

    class Mage : Hero
    {
        public Mage() => Name = "Mage";
        public override string GetDescription() => Name;
    }

    class Paladin : Hero
    {
        public Paladin() => Name = "Paladin";
        public override string GetDescription() => Name;
    }

    abstract class InventoryDecorator : Hero
    {
        protected Hero _hero;
        public InventoryDecorator(Hero hero) => _hero = hero;
        public override string GetDescription() => _hero.GetDescription();
    }

    class Armor : InventoryDecorator
    {
        public Armor(Hero hero) : base(hero) { }
        public override string GetDescription() => _hero.GetDescription() + ", with Armor";
    }

    class Weapon : InventoryDecorator
    {
        public Weapon(Hero hero) : base(hero) { }
        public override string GetDescription() => _hero.GetDescription() + ", with Weapon";
    }

    class Artifact : InventoryDecorator
    {
        public Artifact(Hero hero) : base(hero) { }
        public override string GetDescription() => _hero.GetDescription() + ", with Artifact";
    }

    interface IRenderer
    {
        void Render(string shapeName);
    }

    class VectorRenderer : IRenderer
    {
        public void Render(string shapeName)
        {
            Console.WriteLine($"Drawing {shapeName} as vectors");
        }
    }

    class RasterRenderer : IRenderer
    {
        public void Render(string shapeName)
        {
            Console.WriteLine($"Drawing {shapeName} as pixels");
        }
    }

    abstract class Shape
    {
        protected IRenderer _renderer;
        protected Shape(IRenderer renderer) => _renderer = renderer;
        public abstract void Draw();
    }

    class Circle : Shape
    {
        public Circle(IRenderer renderer) : base(renderer) { }
        public override void Draw() => _renderer.Render("Circle");
    }

    class Square : Shape
    {
        public Square(IRenderer renderer) : base(renderer) { }
        public override void Draw() => _renderer.Render("Square");
    }

    class Triangle : Shape
    {
        public Triangle(IRenderer renderer) : base(renderer) { }
        public override void Draw() => _renderer.Render("Triangle");
    }

   
    interface ITextReader
    {
        char[][] ReadFile(string path);
    }

    class SmartTextReader : ITextReader
    {
        public char[][] ReadFile(string path)
        {
            var lines = File.ReadAllLines(path);
            char[][] result = new char[lines.Length][];
            for (int i = 0; i < lines.Length; i++)
                result[i] = lines[i].ToCharArray();
            return result;
        }
    }

    class SmartTextChecker : ITextReader
    {
        private SmartTextReader _reader = new SmartTextReader();

        public char[][] ReadFile(string path)
        {
            Console.WriteLine($"[LOG] Opening file: {path}");
            char[][] data = _reader.ReadFile(path);
            Console.WriteLine($"[LOG] File read. Lines: {data.Length}, Total chars: {data.Sum(line => line.Length)}");
            Console.WriteLine($"[LOG] Closing file.");
            return data;
        }
    }

    class SmartTextReaderLocker : ITextReader
    {
        private SmartTextReader _reader = new SmartTextReader();
        private Regex _regex;

        public SmartTextReaderLocker(string pattern)
        {
            _regex = new Regex(pattern);
        }

        public char[][] ReadFile(string path)
        {
            if (_regex.IsMatch(path))
            {
                Console.WriteLine("Access denied!");
                return null;
            }
            return _reader.ReadFile(path);
        }
    }

    abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
    }

    class LightTextNode : LightNode
    {
        private string _text;
        public LightTextNode(string text) => _text = text;

        public override string InnerHTML => _text;
        public override string OuterHTML => _text;
    }

    class LightElementNode : LightNode
    {
        private string _tagName;
        private string _displayType;
        private bool _isSelfClosing;
        private List<string> _cssClasses = new List<string>();
        private List<LightNode> _children = new List<LightNode>();

        private Dictionary<string, List<Action>> _eventListeners = new Dictionary<string, List<Action>>();

        public LightElementNode(string tagName, string displayType = "block", bool isSelfClosing = false)
        {
            _tagName = tagName;
            _displayType = displayType;
            _isSelfClosing = isSelfClosing;
        }

        public void AddClass(string cssClass) => _cssClasses.Add(cssClass);
        public void AddChild(LightNode node) => _children.Add(node);

        public void AddEventListener(string eventType, Action callback)
        {
            if (!_eventListeners.ContainsKey(eventType))
                _eventListeners[eventType] = new List<Action>();

            _eventListeners[eventType].Add(callback);
            Console.WriteLine($"[OBSERVER]  Додано слухача на подію '{eventType}' для елемента <{_tagName}>");
        }

        public void RemoveEventListener(string eventType, Action callback)
        {
            if (_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType].Remove(callback);
                Console.WriteLine($"[OBSERVER]  Видалено слухача з події '{eventType}' для елемента <{_tagName}>");
            }
        }

        public void TriggerEvent(string eventType)
        {
            if (_eventListeners.ContainsKey(eventType))
            {
                Console.WriteLine($"[OBSERVER] Тригер події '{eventType}' на <{_tagName}>");
                foreach (var callback in _eventListeners[eventType])
                {
                    callback();
                }
            }
            else
            {
                Console.WriteLine($"[OBSERVER] Немає слухачів на подію '{eventType}' для <{_tagName}>");
            }
        }

        public void Click() => TriggerEvent("click");
        public void MouseOver() => TriggerEvent("mouseover");
        public void MouseLeave() => TriggerEvent("mouseleave");
        public void DoubleClick() => TriggerEvent("dblclick");

        public override string InnerHTML
        {
            get
            {
                if (_isSelfClosing) return "";
                return string.Join("", _children.Select(c => c.OuterHTML));
            }
        }

        public override string OuterHTML
        {
            get
            {
                var classAttr = _cssClasses.Count > 0 ? $" class=\"{string.Join(" ", _cssClasses)}\"" : "";
                if (_isSelfClosing)
                    return $"<{_tagName}{classAttr} />";

                return $"<{_tagName}{classAttr}>{InnerHTML}</{_tagName}>";
            }
        }
    }

    class LightElementNodeFlyweight
    {
        private string _tagName;
        private string _displayType;
        private bool _isSelfClosing;
        private List<string> _cssClasses;

        public LightElementNodeFlyweight(string tagName, string displayType = "block", bool isSelfClosing = false, List<string> cssClasses = null)
        {
            _tagName = tagName;
            _displayType = displayType;
            _isSelfClosing = isSelfClosing;
            _cssClasses = cssClasses ?? new List<string>();
        }

        public string GetOuterHTML(string innerHTML)
        {
            var classAttr = _cssClasses.Count > 0 ? $" class=\"{string.Join(" ", _cssClasses)}\"" : "";
            if (_isSelfClosing)
                return $"<{_tagName}{classAttr} />";
            return $"<{_tagName}{classAttr}>{innerHTML}</{_tagName}>";
        }
    }

    class LightElementNodeWithFlyweight : LightNode
    {
        private LightElementNodeFlyweight _flyweight;
        private string _innerHTML;

        public LightElementNodeWithFlyweight(LightElementNodeFlyweight flyweight, string innerHTML = "")
        {
            _flyweight = flyweight;
            _innerHTML = innerHTML;
        }

        public override string InnerHTML => _innerHTML;
        public override string OuterHTML => _flyweight.GetOuterHTML(_innerHTML);
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("ОРИГІНАЛЬНІ ЗАВДАННЯ ЛР №3 \n");

            Console.WriteLine("Завдання 1: Адаптер");
            var logger = new Logger();
            logger.Log("Console log message");
            logger.Error("Console error message");
            logger.Warn("Console warning message");

            var fileWriter = new FileWriter();
            ILogger fileLogger = new FileLoggerAdapter(fileWriter);
            fileLogger.Log("File log message");
            fileLogger.Error("File error message");
            fileLogger.Warn("File warning message");
            Console.WriteLine("File logs written to log.txt\n");

            Console.WriteLine("Завдання 2: Декоратор");
            Hero warrior = new Warrior();
            warrior = new Armor(warrior);
            warrior = new Weapon(warrior);
            warrior = new Artifact(warrior);
            Console.WriteLine($"Warrior equipment: {warrior.GetDescription()}");

            Hero mage = new Mage();
            mage = new Weapon(mage);
            mage = new Artifact(mage);
            Console.WriteLine($"Mage equipment: {mage.GetDescription()}\n");

            Console.WriteLine("Завдання 3: Міст");
            Shape circle = new Circle(new VectorRenderer());
            circle.Draw();
            Shape square = new Square(new RasterRenderer());
            square.Draw();
            Shape triangle = new Triangle(new RasterRenderer());
            triangle.Draw();
            Console.WriteLine();

            Console.WriteLine("Завдання 4: Проксі");
            string testFile = "test.txt";
            File.WriteAllLines(testFile, new[] { "Hello, World!", "This is a test file.", "Third line here." });
            ITextReader checker = new SmartTextChecker();
            var data = checker.ReadFile(testFile);
            ITextReader locker = new SmartTextReaderLocker(@"restricted.*");
            locker.ReadFile("restricted_file.txt");
            Console.WriteLine();

            Console.WriteLine("Завдання 5: Компонувальник");
            var div = new LightElementNode("div", "block");
            div.AddClass("container");
            div.AddChild(new LightTextNode("Hello, "));
            var span = new LightElementNode("span", "inline");
            span.AddClass("highlight");
            span.AddChild(new LightTextNode("World!"));
            div.AddChild(span);
            Console.WriteLine("OuterHTML:");
            Console.WriteLine(div.OuterHTML);
            Console.WriteLine("InnerHTML:");
            Console.WriteLine(div.InnerHTML);
            Console.WriteLine();

            Console.WriteLine("Завдання 6: Легковаговик");
            var bookLines = new[]
            {
                "The Great Book Title",
                "Short line",
                "   This is a quoted line with leading spaces",
                "This is a normal paragraph with more than twenty characters in it.",
                "Another short one",
                "   Another quote",
                "Final paragraph with sufficient length to be considered normal."
            };
            var h1Fly = new LightElementNodeFlyweight("h1");
            var h2Fly = new LightElementNodeFlyweight("h2");
            var blockquoteFly = new LightElementNodeFlyweight("blockquote");
            var pFly = new LightElementNodeFlyweight("p");
            var htmlNodes = new List<LightNode>();
            for (int i = 0; i < bookLines.Length; i++)
            {
                string line = bookLines[i];
                if (i == 0)
                    htmlNodes.Add(new LightElementNodeWithFlyweight(h1Fly, line));
                else if (line.Length < 20)
                    htmlNodes.Add(new LightElementNodeWithFlyweight(h2Fly, line));
                else if (line.StartsWith(" "))
                    htmlNodes.Add(new LightElementNodeWithFlyweight(blockquoteFly, line.Trim()));
                else
                    htmlNodes.Add(new LightElementNodeWithFlyweight(pFly, line));
            }
            Console.WriteLine("HTML representation of book text:");
            foreach (var node in htmlNodes)
            {
                Console.WriteLine(node.OuterHTML);
            }
            Console.WriteLine("\nMemory usage demonstration: All <h2> elements share the same flyweight object.");
            Console.WriteLine($"Number of flyweight objects created: 4 (h1, h2, blockquote, p)");
            Console.WriteLine($"Number of HTML nodes created: {htmlNodes.Count}\n");

            Console.WriteLine(" ЗАВДАННЯ 3: СПОСТЕРІГАЧ (EVENT LISTENER) \n");

            var button = new LightElementNode("button", "inline");
            button.AddClass("btn-primary");
            button.AddChild(new LightTextNode("Click me!"));

            Console.WriteLine("Згенерований HTML:");
            Console.WriteLine(button.OuterHTML);
            Console.WriteLine();

            button.AddEventListener("click", () => Console.WriteLine("   Клік на кнопці!"));
            button.AddEventListener("click", () => Console.WriteLine("   Логуємо клік у файл (симуляція)"));
            button.AddEventListener("mouseover", () => Console.WriteLine("   Мишка над кнопкою"));
            button.AddEventListener("mouseleave", () => Console.WriteLine("   Мишка покинула кнопку"));
            button.AddEventListener("dblclick", () => Console.WriteLine("  Подвійний клік!"));

            Console.WriteLine("\nСимуляція подій:");
            button.MouseOver();
            button.Click();
            button.DoubleClick();
            button.MouseLeave();

            Console.WriteLine("\nПриклад 2: Контейнер з елементами");
            var container = new LightElementNode("div", "block");
            container.AddClass("card");

            var title = new LightElementNode("h3", "block");
            title.AddChild(new LightTextNode("Заголовок"));

            var content = new LightElementNode("p", "block");
            content.AddChild(new LightTextNode("Це вміст картки."));

            container.AddChild(title);
            container.AddChild(content);

            title.AddEventListener("click", () => Console.WriteLine("  Клік на заголовку!"));
            content.AddEventListener("mouseover", () => Console.WriteLine("  Мишка над текстом"));

            Console.WriteLine("HTML контейнера:");
            Console.WriteLine(container.OuterHTML);
            Console.WriteLine("\nСимуляція подій на контейнері:");
            title.Click();
            content.MouseOver();

            Console.WriteLine("\nДемонстрацію Спостерігача завершено!");

            File.Delete(testFile);

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}