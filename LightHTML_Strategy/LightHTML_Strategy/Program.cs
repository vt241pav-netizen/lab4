using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LightHTML_Strategy
{
    public abstract class LightNode
    {
        public abstract string OuterHTML { get; }
        public abstract string InnerHTML { get; }
    }

    public class LightTextNode : LightNode
    {
        private string _text;

        public LightTextNode(string text)
        {
            _text = text;
        }

        public override string InnerHTML => _text;
        public override string OuterHTML => _text;
    }

    public class LightElementNode : LightNode
    {
        private string _tagName;
        private string _displayType;
        private bool _isSelfClosing;
        private List<string> _cssClasses = new List<string>();
        private List<LightNode> _children = new List<LightNode>();

        public LightElementNode(string tagName, string displayType = "block", bool isSelfClosing = false)
        {
            _tagName = tagName;
            _displayType = displayType;
            _isSelfClosing = isSelfClosing;
        }

        public void AddClass(string cssClass) => _cssClasses.Add(cssClass);
        public void AddChild(LightNode node) => _children.Add(node);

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

    public interface IImageLoadingStrategy
    {
        byte[] LoadImage(string href);
        string GetSourceType();
    }

    public class FileSystemImageStrategy : IImageLoadingStrategy
    {
        public byte[] LoadImage(string href)
        {
            Console.WriteLine($"   Завантаження з файлу: {href}");

            if (File.Exists(href))
            {
                byte[] data = File.ReadAllBytes(href);
                Console.WriteLine($"   Завантажено {data.Length} байт");
                return data;
            }

            Console.WriteLine($"   Файл не знайдено: {href}");
            return new byte[0];
        }

        public string GetSourceType() => "локальний файл";
    }

    public class NetworkImageStrategy : IImageLoadingStrategy
    {
        public byte[] LoadImage(string href)
        {
            Console.WriteLine($"   Завантаження з мережі: {href}");

            if (href.StartsWith("http://") || href.StartsWith("https://"))
            {
                Random rnd = new Random();
                byte[] data = new byte[rnd.Next(1000, 50000)];
                Console.WriteLine($"   Завантажено {data.Length} байт (симуляція HTTP-запиту)");
                return data;
            }

            Console.WriteLine($"   Невірний URL: {href}");
            return new byte[0];
        }

        public string GetSourceType() => "мережевий ресурс";
    }

    public class CachedImageStrategy : IImageLoadingStrategy
    {
        private IImageLoadingStrategy _innerStrategy;
        private Dictionary<string, byte[]> _cache = new Dictionary<string, byte[]>();

        public CachedImageStrategy(IImageLoadingStrategy innerStrategy)
        {
            _innerStrategy = innerStrategy;
        }

        public byte[] LoadImage(string href)
        {
            if (_cache.ContainsKey(href))
            {
                Console.WriteLine($"   [CACHE] Повертаємо з кешу: {href}");
                return _cache[href];
            }

            byte[] data = _innerStrategy.LoadImage(href);
            _cache[href] = data;
            Console.WriteLine($"   [CACHE] Збережено в кеш: {href}");
            return data;
        }

        public string GetSourceType() => $"кешований ({_innerStrategy.GetSourceType()})";
    }

    public class ImageElement : LightNode
    {
        private string _src;
        private string _alt;
        private string _width;
        private string _height;
        private IImageLoadingStrategy _strategy;
        private byte[] _imageData;

        public ImageElement(string src, string alt = "", IImageLoadingStrategy strategy = null)
        {
            _src = src;
            _alt = alt;
            _width = "";
            _height = "";
            _strategy = strategy ?? new NetworkImageStrategy();
        }

        public void SetSize(string width, string height)
        {
            _width = width;
            _height = height;
        }

        public void SetStrategy(IImageLoadingStrategy strategy)
        {
            _strategy = strategy;
            Console.WriteLine($"   Стратегію змінено на: {_strategy.GetSourceType()}");
        }

        public byte[] Load()
        {
            Console.WriteLine($"   Завантаження зображення: {_src}");
            _imageData = _strategy.LoadImage(_src);
            Console.WriteLine($"   Отримано {_imageData?.Length ?? 0} байт");
            return _imageData;
        }

        public int GetImageSize() => _imageData?.Length ?? 0;

        public bool IsLoaded() => _imageData != null && _imageData.Length > 0;

        public override string InnerHTML => "";

        public override string OuterHTML
        {
            get
            {
                string altAttr = string.IsNullOrEmpty(_alt) ? "" : $" alt=\"{_alt}\"";
                string widthAttr = string.IsNullOrEmpty(_width) ? "" : $" width=\"{_width}\"";
                string heightAttr = string.IsNullOrEmpty(_height) ? "" : $" height=\"{_height}\"";
                return $"<img src=\"{_src}\"{altAttr}{widthAttr}{heightAttr} />";
            }
        }

        public string GetInfo()
        {
            return $"[Image: {_src}, strategy: {_strategy.GetSourceType()}, loaded: {(_imageData != null ? $"{_imageData.Length} bytes" : "not loaded")}]";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ЗАВДАННЯ 4: СТРАТЕГІЯ (IMAGE LOADING)\n");

            string testImagePath = "test_image.jpg";
            byte[] testData = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46 };
            File.WriteAllBytes(testImagePath, testData);

            Console.WriteLine("1️⃣ Зображення з файлової системи:");
            var fileImage = new ImageElement(testImagePath, "Test image", new FileSystemImageStrategy());
            fileImage.SetSize("200", "150");
            Console.WriteLine($"   HTML: {fileImage.OuterHTML}");
            fileImage.Load();
            Console.WriteLine($"   Стан: {fileImage.GetInfo()}");

            Console.WriteLine("\n2️⃣ Зображення з мережі:");
            var webImage = new ImageElement("https://example.com/photo.png", "Online photo", new NetworkImageStrategy());
            Console.WriteLine($"   HTML: {webImage.OuterHTML}");
            webImage.Load();
            Console.WriteLine($"   Стан: {webImage.GetInfo()}");

            Console.WriteLine("\n3️⃣ Зображення з кешуванням:");
            var cachedImage = new ImageElement("https://example.com/logo.png", "Logo", new CachedImageStrategy(new NetworkImageStrategy()));
            cachedImage.Load();  
            cachedImage.Load();  
            Console.WriteLine($"   Стан: {cachedImage.GetInfo()}");

            Console.WriteLine("\n4️⃣ Динамічна зміна стратегії:");
            var dynamicImage = new ImageElement("dynamic.png", "Dynamic image", new NetworkImageStrategy());
            Console.WriteLine($"   Початкова стратегія: {dynamicImage.GetInfo()}");
            dynamicImage.Load();

            dynamicImage.SetStrategy(new FileSystemImageStrategy());
            dynamicImage.Load();

            Console.WriteLine("\n5️⃣ Використання в HTML структурі:");
            var container = new LightElementNode("div", "block");
            container.AddClass("gallery");
            container.AddChild(new LightTextNode("\n  "));
            container.AddChild(fileImage);
            container.AddChild(new LightTextNode("\n  "));
            container.AddChild(webImage);
            container.AddChild(new LightTextNode("\n"));

            Console.WriteLine("   Згенерований HTML:");
            Console.WriteLine(container.OuterHTML);

            Console.WriteLine("\n6️⃣ Обробка помилок:");
            var brokenImage = new ImageElement("nonexistent.jpg", "Missing image", new FileSystemImageStrategy());
            brokenImage.Load();

            var badUrlImage = new ImageElement("not_a_url", "Bad URL", new NetworkImageStrategy());
            badUrlImage.Load();

            File.Delete(testImagePath);

            Console.WriteLine("\n Демонстрацію Стратегії завершено!");
            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}