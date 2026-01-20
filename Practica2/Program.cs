using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica2
{
    class Rabotnik
    {
        public string ФИО;
        public double Оклад;

        public Rabotnik(string фио, double оклад)
        {
            ФИО = фио;
            Оклад = оклад;
        }

        public virtual void Показать()
        {
            Console.WriteLine($"Работник: ФИО={ФИО}, Зарплата={Оклад}");
        }

        public virtual double Зарплата()
        {
            return Оклад;
        }
    }

    class Injener : Rabotnik
    {
        public string Специальность;

        public Injener(string фио, double оклад, string специальность)
            : base(фио, оклад)
        {
            Специальность = специальность;
        }

        public override void Показать()
        {
            Console.WriteLine($"Инженер: ФИО={ФИО}, зарплата={Зарплата()}");
        }
    }

    class Продавец : Rabotnik
    {
        public double ОбъемПродаж;

        public Продавец(string фио, double оклад, double объемПродаж)
            : base(фио, оклад)
        {
            ОбъемПродаж = объемПродаж;
        }

        public override void Показать()
        {
            Console.WriteLine($"Продавец: ФИО={ФИО}, зарплата={Зарплата()}");
        }

        public override double Зарплата()
        {
            // Оклад + 5% от продаж
            return base.Зарплата() + (ОбъемПродаж * 0.05);
        }
    }

    class Program
    {
        static void Main()
        {
            // Создаем объекты
            Rabotnik rab = new Rabotnik("Андоскин Даниил Валентинович", 330000);
            Injener inj = new Injener("Павлюхин Владислав Сергеевич", 250000, "Программист");


            // Сохраняем в список
            List<Rabotnik> Список = new List<Rabotnik>();
            Список.Add(rab);
            Список.Add(inj);

            // Вызываем методы в цикле
            Console.WriteLine("Список всех работников:");

            foreach (Rabotnik Человек in Список)
            {
                Человек.Показать();
            }

            Console.WriteLine("\nЗарплаты:");

            foreach (Rabotnik Человек in Список)
            {
                Console.WriteLine($"{Человек.ФИО}: {Человек.Зарплата()} руб.");
            }
            Console.WriteLine("\nРаботу выполнил студент группы 33ИС Андоскин Даниил");
            Console.ReadKey();
        }
    }
}
