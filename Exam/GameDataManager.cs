using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Экзамен
{
    internal class GameDataManager
    {
        private GameItem[] items;

        public GameDataManager(GameItem[] gameItems)
        {
            items = gameItems;
        }

        public GameItem FindItemById(int id)
        {
            if (items == null || items.Length == 0)
            {
                return null;
            }

            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].id == id)
                {
                    return items[i];
                }
            }
            return null;
        }

        public GameItem[] FindItemsByValue(int minValue, int maxValue)
        {
            if (items == null || items.Length == 0)
            {
                return new GameItem[0];
            }
            int count = 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].value >= minValue && items[i].value <= maxValue)
                {
                    count++;
                }
            }
            GameItem[] result = new GameItem[count];
            int index = 0;
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].value >= minValue && items[i].value <= maxValue)
                {
                    result[index] = items[i];
                    index++;
                }
            }

            return result;
        }

        public void SortByValue()
        {
            if (items == null || items.Length <= 1)
            {
                return;
            }

            for (int i = 0; i < items.Length - 1; i++)
            {
                for (int n = 0; n < items.Length - 1 - i; n++)
                {
                    if (items[n].value < items[n + 1].value)
                    {
                        GameItem temp = items[n];
                        items[n] = items[n + 1];
                        items[n + 1] = temp;
                    }
                }
            }
        }

        public int GetMaxValue()
        {
            if (items == null || items.Length == 0)
            {
                return 0;
            }

            int max = items[0].value;
            for (int i = 1; i < items.Length; i++)
            {
                if (items[i].value > max)
                {
                    max = items[i].value;
                }
            }
            return max;
        }

        public int GetMinValue()
        {
            if (items == null || items.Length == 0)
            {
                return 0;
            }

            int min = items[0].value;
            for (int i = 1; i < items.Length; i++)
            {
                if (items[i].value < min)
                {
                    min = items[i].value;
                }
            }
            return min;
        }
    }
}

