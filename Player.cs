using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace DailyLifeoftheStrongest
{
    public class Player
    {
        public string Name { get; set; }
        public int Level { get; private set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int XP { get; set; }
        public int XPToNext { get; private set; }
        public double CritChance { get; set; }
        public Image IdleSprite { get; set; }
        public Image AttackSprite { get; set; }

        public Player(string name, int attack, int level, int maxHP, Image idleSprite, Image attackSprite)
        {
            Name = name;
            Attack = attack;
            Defense = 5;
            Level = level;
            MaxHP = maxHP;
            HP = maxHP;
            IdleSprite = idleSprite;
            AttackSprite = attackSprite;
            XP = 0;
            XPToNext = 100;
            CritChance = 0.5;
        }

        public bool GainXP(int amount)
        {
            XP += amount;
            if (XP >= XPToNext)
            {
                XP -= XPToNext;
                LevelUp();
                return true;
            }
            return false;
        }

        private void LevelUp()
        {
            Level++;
            MaxHP += 20;
            Attack += 5;
            Defense += 3;
            HP = MaxHP;
            XPToNext = (int)(XPToNext * 1.5);
        }
    }
}