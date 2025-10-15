using System;

namespace ZodiacApp
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ ===");
                Console.WriteLine("1 - Визначити знак зодiаку за номером");
                Console.WriteLine("0 - Вихiд");
                Console.Write("\nВаш вибiр: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "0":
                        Console.WriteLine("До побачення!");
                        return;

                    case "1":
                        DefineZodiacSign();
                        break;

                    default:
                        Console.WriteLine("⚠ Помилка! Невiрний вибiр у меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void DefineZodiacSign()
        {
            Console.Clear();
            Console.WriteLine("=== Визначення знака зодiаку ===");

            int number = SafeInput("Введiть номер знака зодiаку (1–12): ", 1, 12);

            string zodiacName = "";

            switch (number)
            {
                case 1: zodiacName = "♈ Овен (21 березня – 20 квiтня)"; break;
                case 2: zodiacName = "♉ Телець (21 квiтня – 20 травня)"; break;
                case 3: zodiacName = "♊ Близнюки (21 травня – 21 червня)"; break;
                case 4: zodiacName = "♋ Рак (22 червня – 22 липня)"; break;
                case 5: zodiacName = "♌ Лев (23 липня – 23 серпня)"; break;
                case 6: zodiacName = "♍ Дiва (24 серпня – 23 вересня)"; break;
                case 7: zodiacName = "♎ Терези (24 вересня – 23 жовтня)"; break;
                case 8: zodiacName = "♏ Скорпiон (24 жовтня – 22 листопада)"; break;
                case 9: zodiacName = "♐ Стрiлець (23 листопада – 21 грудня)"; break;
                case 10: zodiacName = "♑ Козорiг (22 грудня – 20 сiчня)"; break;
                case 11: zodiacName = "♒ Водолiй (21 сiчня – 19 лютого)"; break;
                case 12: zodiacName = "♓ Риби (20 лютого – 20 березня)"; break;
                default:
                    zodiacName = "❌ Невiрний номер знака зодiаку.";
                    break;
            }

            Console.WriteLine($"\nВаш знак зодiаку: {zodiacName}");
            Pause();
        }

        // Безпечне введення цілого числа в межах [min; max]
        static int SafeInput(string message, int min, int max)
        {
            int number;
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                // Перевірка, чи це число
                if (!int.TryParse(input, out number))
                {
                    Console.WriteLine("⚠ Помилка! Введiть цiле число.");
                    continue;
                }

                // Перевірка діапазону
                if (number < min || number > max)
                {
                    Console.WriteLine($"⚠ Помилка! Введiть число вiд {min} до {max}.");
                    continue;
                }

                return number;
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатиснiть будь-яку клавiшу для повернення до меню...");
            Console.ReadKey();
        }
    }
}
