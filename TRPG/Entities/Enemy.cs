using TRPG.Entities;

namespace TRPG.Entities
{
    public class Enemy : Character
    {
        public int GoldReward { get; set; }
        public int ExperienceReward { get; set; }

        public Enemy(string name, int health, int attack, int defense, int goldReward, int experienceReward)
            : base(name, health, attack, defense)
        {
            GoldReward = goldReward;
            ExperienceReward = experienceReward;
        }
    }
}
