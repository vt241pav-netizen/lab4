using System;
using System.Collections.Generic;

namespace MediatorDemo
{
    interface IMediator
    {
        void RequestLanding(Aircraft aircraft);
        void NotifyRunwayFree(Runway runway);
    }

    class CommandCentre : IMediator
    {
        private List<Runway> runways = new List<Runway>();

        public void AddRunway(Runway runway)
        {
            runways.Add(runway);
            runway.SetMediator(this);
        }

        public void RequestLanding(Aircraft aircraft)
        {
            foreach (var runway in runways)
            {
                if (runway.IsAvailable())
                {
                    runway.Occupy();
                    Console.WriteLine($" Літак {aircraft.GetName()} отримав дозвіл на посадку на {runway.GetName()}");
                    return;
                }
            }
            Console.WriteLine($" Літак {aircraft.GetName()} не може приземлитися: всі смуги зайняті");
        }

        public void NotifyRunwayFree(Runway runway)
        {
            Console.WriteLine($" {runway.GetName()} тепер вільна. Очікуємо наступний літак.");
        }
    }

    class Aircraft
    {
        private string name;
        private IMediator mediator;

        public Aircraft(string name, IMediator mediator)
        {
            this.name = name;
            this.mediator = mediator;
        }

        public string GetName() => name;

        public void RequestLanding()
        {
            Console.WriteLine($" Літак {name} запитує посадку...");
            mediator.RequestLanding(this);
        }
    }

    class Runway
    {
        private string name;
        private IMediator mediator;
        private bool available = true;

        public Runway(string name)
        {
            this.name = name;
        }

        public void SetMediator(IMediator mediator) => this.mediator = mediator;
        public string GetName() => name;
        public bool IsAvailable() => available;

        public void Occupy()
        {
            available = false;
            Console.WriteLine($" {name} зайнята");
        }

        public void Free()
        {
            available = true;
            Console.WriteLine($" {name} звільнена");
            mediator.NotifyRunwayFree(this);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("ЗАВДАННЯ 2: ПОСЕРЕДНИК (MEDIATOR)\n");

            var centre = new CommandCentre();

            var runway1 = new Runway("Злітна смуга A");
            var runway2 = new Runway("Злітна смуга B");

            centre.AddRunway(runway1);
            centre.AddRunway(runway2);

            var aircraft1 = new Aircraft("A320", centre);
            var aircraft2 = new Aircraft("Boeing 737", centre);
            var aircraft3 = new Aircraft("Embraer E195", centre);

            Console.WriteLine(" Ситуація 1: Посадка першого літака ");
            aircraft1.RequestLanding();

            Console.WriteLine("\n Ситуація 2: Посадка другого літака (є вільна смуга) ");
            aircraft2.RequestLanding();

            Console.WriteLine("\n Ситуація 3: Посадка третього літака (немає вільних смуг) ");
            aircraft3.RequestLanding();

            Console.WriteLine("\n Ситуація 4: Звільнення смуги і посадка третього літака ");
            runway1.Free();
            aircraft3.RequestLanding();

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}