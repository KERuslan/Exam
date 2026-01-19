using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Экзамен
{
    internal class ExperienceSystem
    {
        public int currentExp;

        public int currentLevel;

        public int expToNextLevel;

        public ExperienceSystem()
        {
            currentLevel = 1;

            currentExp = 0;
            expToNextLevel = 100 * currentLevel * currentLevel;
        }

        public void AddExperience(int exp)
        {
            if (exp < 0)
            {
                Console.WriteLine("Опыт не должен быть отрицателным");
                return;
            }

            currentExp += exp;


            while (currentExp >= expToNextLevel)
            {
                currentExp -= expToNextLevel;

                currentLevel++;

                expToNextLevel = 100 * currentLevel * currentLevel;
            }
        }

        public string GetProgress()
        {
            return $"Урвoень {currentLevel} - {currentExp}/{expToNextLevel} Exp";
        }
    }
}