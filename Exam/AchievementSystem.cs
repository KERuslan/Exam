using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Экзамен
{
    internal class AchievementSystem
    {
        private List<Achievement> achievements;

        public AchievementSystem()
        {
            achievements = new List<Achievement>();
        }

        public void AddAchievement(Achievement achievement)
        {
            achievements.Add(achievement);
        }

        public bool UnlockAchievement(int achievementId)
        {
            for (int i = 0; i < achievements.Count; i++)
            {
                if(achievements[i].id == achievementId)
                {
                    achievements[i].isUnlocked = true;

                    return true;
                }

            }
        return false;
        }
        public Achievement GetAchievement(int achievementId)
        {
            for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].id == achievementId)
                {
                    return achievements[i];
                }
            }

            return null;
        }
        public int GetUnlockedCount()
        {
            int count = 0;
            for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].isUnlocked)
                {
                    count++;
                }
            }
            return count;
        }

        public List<Achievement> GetAllUnlocked()
        {
            List<Achievement> unlocked = new List<Achievement>();
            for (int i = 0; i < achievements.Count; i++)
            {
                if (achievements[i].isUnlocked)
                {
                    unlocked.Add(achievements[i]);
                }
            }
            return unlocked;
        }

        public string GetProgress()
        {
            return $"Достижения {GetUnlockedCount()}/{achievements.Count}";
        }
    }
    
}
