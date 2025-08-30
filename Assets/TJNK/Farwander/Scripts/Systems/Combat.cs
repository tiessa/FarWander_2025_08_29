using UnityEngine;

namespace TJNK.Farwander.Systems
{
    using TJNK.Farwander.Entities;

    public static class Combat
    {
        public static void BumpAttack(Actor attacker, Actor defender)
        {
            if (attacker == null || defender == null || !attacker.IsAlive || !defender.IsAlive) return;
            int baseDmg = 1 + Mathf.Max(0, attacker.Stats.Str - 10) / 2;
            defender.Stats.HP -= baseDmg;
            if (defender.Stats.HP < 0) defender.Stats.HP = 0;
        }
    }
}
