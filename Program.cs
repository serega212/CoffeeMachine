using System;
using System.Collections.Generic;
using System.Linq;

namespace CoffeeMachineApp
{
    // Класс описывающий напиток
    public class Drink
    {
        public string Name { get; set; }
        public int Price { get; set; }

        public Drink(string name, int price)
        {
            Name = name;
            Price = price;
        }
    }

    // Класс Кофемашины
    public class CoffeeMachine
    {
        // Словарь: Номинал -> Количество
        private Dictionary<int, int> _cashInventory;
        private List<Drink> _menu;

        public CoffeeMachine()
        {
            // Инициализация меню
            _menu = new List<Drink>
            {
                new Drink("Эспрессо", 100),
                new Drink("Капучино", 150),
                new Drink("Латте", 200)
            };

            // Инициализация кассы (заполним для теста)
            _cashInventory = new Dictionary<int, int>
            {
                { 10, 20 },  // 20 монет по 10
                { 50, 10 },  // 10 купюр по 50
                { 100, 10 }, // 10 купюр по 100
                { 200, 5 },  // 5 купюр по 200
                { 500, 2 }   // 2 купюры по 500
            };
        }

        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== КОФЕМАШИНА ===");
                Console.WriteLine("Баланс машины (для отладки): " + string.Join(", ", _cashInventory.Select(x => $"{x.Key}x{x.Value}")));
                Console.WriteLine("\nМеню:");

                for (int i = 0; i < _menu.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {_menu[i].Name} - {_menu[i].Price} руб.");
                }
                Console.WriteLine("0. Выход");

                Console.Write("\nВыберите напиток: ");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > _menu.Count)
                {
                    ShowMessage("Неверный выбор!");
                    continue;
                }

                if (choice == 0) break;

                ProcessOrder(_menu[choice - 1]);
            }
        }

        private void ProcessOrder(Drink drink)
        {
            Console.WriteLine($"\nВы выбрали: {drink.Name} ({drink.Price} руб.)");
            Console.Write("Введите сумму для оплаты: ");

            if (!int.TryParse(Console.ReadLine(), out int depositedAmount))
            {
                ShowMessage("Некорректная сумма.");
                return;
            }

            if (depositedAmount < drink.Price)
            {
                ShowMessage("Недостаточно средств. Деньги возвращены.");
                return;
            }

            int changeNeeded = depositedAmount - drink.Price;

            if (changeNeeded == 0)
            {
                // Сдача не нужна, просто принимаем деньги (упрощенно добавим одну купюру в кассу, если это был бы реальный кейс)
                ShowMessage("Спасибо! Ваш напиток готов. Сдачи не требуется.");
                return;
            }

            // Пытаемся рассчитать сдачу
            try
            {
                var changeToGive = CalculateChange(changeNeeded);

                // Если мы здесь, значит сдача успешно рассчитана. 
                // Нужно вычесть выданные купюры из инвентаря.
                foreach (var item in changeToGive)
                {
                    _cashInventory[item.Key] -= item.Value;
                }

                // Вывод сдачи
                Console.WriteLine("\nВаша сдача:");
                foreach (var item in changeToGive)
                {
                    Console.WriteLine($"Номинал {item.Key}: {item.Value} шт.");
                }
                ShowMessage("Напиток готов! Заберите сдачу.");
            }
            catch (InvalidOperationException ex)
            {
                ShowMessage($"Ошибка: {ex.Message}. Возврат внесенных средств.");
            }
        }

        // --- ЛОГИКА LINQ ---
        private Dictionary<int, int> CalculateChange(int amountToReturn)
        {
            // Создаем временную копию кассы, чтобы "симулировать" выдачу
            // Если выдать не получится, мы не должны испортить реальный баланс машины
            var tempInventory = new Dictionary<int, int>(_cashInventory);

            // Сюда будем складывать купюры для выдачи
            var resultChange = new Dictionary<int, int>();

            int remainingAmount = amountToReturn;

            // Пока не выдали всю сумму
            while (remainingAmount > 0)
            {
                /* 
                 * LINQ ЛОГИКА (Как в задании):
                 * 1. Берем купюры, которые меньше или равны остатку (.Where)
                 * 2. И которых у нас в наличии > 0
                 * 3. Сортируем по убыванию КОЛИЧЕСТВА (kv.Value), чтобы отдавать те, которых много (равномерность износа)
                 * 4. Затем по убыванию номинала (kv.Key), чтобы не давать мелочью, если количеств поровну
                 */
                var bestNominal = tempInventory
                    .Where(kv => kv.Key <= remainingAmount && kv.Value > 0)
                    .OrderByDescending(kv => kv.Value) // Приоритет тем, которых много
                    .ThenByDescending(kv => kv.Key)    // Вторичный приоритет - крупность
                    .Select(kv => (int?)kv.Key)        // Преобразуем в Nullable int для проверки
                    .FirstOrDefault();

                // Если bestNominal null, значит мы не нашли подходящей купюры, хотя сумма еще осталась
                if (bestNominal == null)
                {
                    throw new InvalidOperationException("Невозможно выдать сдачу имеющимися купюрами");
                }

                int nominal = bestNominal.Value;

                // Добавляем в результат
                if (!resultChange.ContainsKey(nominal))
                    resultChange[nominal] = 0;
                resultChange[nominal]++;

                // Уменьшаем во временном хранилище и уменьшаем долг
                tempInventory[nominal]--;
                remainingAmount -= nominal;
            }

            return resultChange;
        }

        private void ShowMessage(string message)
        {
            Console.WriteLine("\n" + message);
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CoffeeMachine machine = new CoffeeMachine();
            machine.Run();
        }
    }
}