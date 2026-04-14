using System;

namespace ChainOfResponsibilityDemo
{
    abstract class SupportHandler
    {
        protected SupportHandler next;

        public void SetNext(SupportHandler next)
        {
            this.next = next;
        }

        public void HandleRequest(int level, string problem)
        {


            if (CanHandle(problem))
            {
                Console.WriteLine($"Оброблено на рівні {level}: {problem}");
            }
            else if (next != null)
            {
                next.HandleRequest(level + 1, problem);
            }
            else
            {
                Console.WriteLine($"Жоден рівень не підтримує: {problem}");
            }
        }

        protected abstract bool CanHandle(string problem);
    }

    class Level1Handler : SupportHandler
    {

        protected override bool CanHandle(string problem)
        {

            return problem.Equals("1", StringComparison.OrdinalIgnoreCase);
        }
    }

    class Level2Handler : SupportHandler
    {
        protected override bool CanHandle(string problem)
        {

            return problem.Equals("2", StringComparison.OrdinalIgnoreCase);
        }
    }

    class Level3Handler : SupportHandler
    {
        protected override bool CanHandle(string problem)
        {
            return problem.Equals("3", StringComparison.OrdinalIgnoreCase);
        }
    }

    class Level4Handler : SupportHandler
    {
        protected override bool CanHandle(string problem)
        {

            return problem.Equals("4", StringComparison.OrdinalIgnoreCase);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ЗАВДАННЯ 1: ЛАНЦЮЖОК ВІДПОВІДАЛЬНОСТЕЙ\n");

            var level1 = new Level1Handler();
            var level2 = new Level2Handler();
            var level3 = new Level3Handler();
            var level4 = new Level4Handler();

            level1.SetNext(level2);
            level2.SetNext(level3);
            level3.SetNext(level4);

            bool success = false;

            while (!success)
            {
                Console.Write("\nВведіть проблему (пароль, інтернет, білінг, скарга): ");
                string problem = Console.ReadLine();

                if (string.IsNullOrEmpty(problem))
                {
                    Console.WriteLine("Будь ласка, введіть проблему.");
                    continue;
                }

                level1.HandleRequest(1, problem);

                if (problem.Equals("1", StringComparison.OrdinalIgnoreCase) ||
                    problem.Equals("2", StringComparison.OrdinalIgnoreCase) ||
                    problem.Equals("3", StringComparison.OrdinalIgnoreCase) ||
                    problem.Equals("4", StringComparison.OrdinalIgnoreCase))
                {
                    success = true;
                    Console.WriteLine("\nПроблему вирішено! Дякуємо за звернення.");
                }
                else
                {
                    Console.WriteLine("\nПроблему не розпізнано. Спробуйте ще раз.");
                }
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}