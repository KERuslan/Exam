using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Экзамен
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Первоe Задание");
            ExperienceSystem exp = new ExperienceSystem();
            Console.WriteLine(exp.GetProgress());
            exp.AddExperience(150);
            Console.WriteLine(exp.GetProgress());
            exp.AddExperience(1500);
            Console.WriteLine(exp.GetProgress());

            Console.WriteLine();

            Console.WriteLine("Второе здание");
            AchievementSystem achSystem = new AchievementSystem();
            Achievement ach1 = new Achievement();
            ach1.id = 1;
            ach1.name = "Успешная Сессия";
            ach1.description = "Сдайте прогу на крутой балл";
            achSystem.AddAchievement(ach1);
            achSystem.UnlockAchievement(1);
            Console.WriteLine(achSystem.GetProgress());

            Console.WriteLine();

            Console.WriteLine("Третье задание");
            Leaderboard board = new Leaderboard();
            board.AddScore("Гриша", 1500);
            board.AddScore("Ильнур Абый", 2000);
            board.AddScore("Руслан", 1200);
            Console.WriteLine($"Место Ильнур Абый {board.GetPlayerRank("Ильнур Абый")}");
            Console.WriteLine($"Средний балл очков {board.GetAverageScore():F2}");

            Console.WriteLine();

            Console.WriteLine("Четверое задание");
            GameItem[] gameItems = new GameItem[3];
            gameItems[0] = new GameItem { id = 1, name = "Меч", value = 100 };
            gameItems[1] = new GameItem { id = 2, name = "Щит", value = 50 };
            gameItems[2] = new GameItem { id = 3, name = "Кольцо", value = 200 };
            GameDataManager manager = new GameDataManager(gameItems);
            GameItem[] found = manager.FindItemsByValue(50, 150);
            Console.WriteLine($"Найдено предметов {found.Length}");
            Console.WriteLine($"Максмальмальное значение {manager.GetMaxValue()}");
            Console.WriteLine($"Мининмальное значение {manager.GetMinValue()}");

            Console.ReadKey();
        }
    }
}
