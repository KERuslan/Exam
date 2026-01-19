using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Экзамен
{
    internal class Leaderboard
    {
        private List<PlayerScore> scores;

        public Leaderboard()
        {
            scores = new List<PlayerScore>();
        }


        public void AddScore(string playerName, int score)
        {
            for (int i = 0; i < scores.Count; i++)
            {
                if (scores[i].playerName == playerName)
                {
                    if (score > scores[i].score)
                    {
                        scores[i].score = score;
                    }
                    return;
                }
            }
            PlayerScore newScore = new PlayerScore();
            newScore.playerName = playerName;

            newScore.score = score;
            scores.Add(newScore);
        }
        public List<PlayerScore> GetTopPlayers(int count)
        {
            for (int i = 0; i < scores.Count - 1; i++)
            {
                for (int k = 0; k < scores.Count - 1 - i; k++)
                {
                    if (scores[k].score < scores[k + 1].score)
                    {
                        PlayerScore temp = scores[k];
                        scores[k] = scores[k + 1];
                        scores[k + 1] = temp;
                    }
                }
            }

            List<PlayerScore> top = new List<PlayerScore>();
            int lim = count < scores.Count ? count : scores.Count;
            for (int i = 0; i < lim; i++)
            {
                top.Add(scores[i]);
            }
            return top;
        }
        public int GetPlayerRank(string playerName)
        {
            GetTopPlayers(scores.Count);
            for (int i = 0; i < scores.Count; i++)
            {
                if (scores[i].playerName == playerName)
                {
                    return i + 1;
                }
            }
            return -1;
        }

        public double GetAverageScore()
        {
            if (scores.Count == 0)
            {
                return 0;
            }

            int sum = 0;
            for (int i = 0; i < scores.Count; i++)
            {
                sum += scores[i].score;
            }
            return (double)sum / scores.Count;
        }

    }
}