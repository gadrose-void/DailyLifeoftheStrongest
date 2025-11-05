using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace DailyLifeoftheStrongest
{
    public class Enemy
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int HP { get; set; }
        public int MaxHP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public double CritChance { get; set; }
        public Image IdleSprite { get; set; }
        public Image AttackSprite { get; set; }

        public Enemy(string name, int level, int maxHP, int attack, Image idleSprite, Image attackSprite = null)
        {
            Name = name;
            Level = level;
            MaxHP = maxHP;
            HP = maxHP;
            Attack = attack;
            Defense = 5 + (level * 2);
            CritChance = 0.05 + (level * 0.01);
            IdleSprite = idleSprite;
            AttackSprite = attackSprite ?? idleSprite;
        }
    }
}