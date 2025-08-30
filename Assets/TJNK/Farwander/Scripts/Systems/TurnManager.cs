using System.Collections.Generic;

namespace TJNK.Farwander.Systems
{
    using TJNK.Farwander.Entities;

    public class TurnManager
    {
        readonly List<Actor> actors = new();
        int index = 0;

        public void AddActor(Actor a)
        {
            if (!actors.Contains(a)) actors.Add(a);
        }

        public IEnumerable<Actor> AllActors => actors;

        public Actor Current => actors.Count == 0 ? null : actors[index % actors.Count];

        public void RemoveDead()
        {
            actors.RemoveAll(a => a == null || !a.IsAlive);
            if (index >= actors.Count) index = 0;
        }

        public void Next()
        {
            if (actors.Count == 0) return;
            index = (index + 1) % actors.Count;
        }

        public void ResetIndexTo(Actor a)
        {
            int i = actors.IndexOf(a);
            if (i >= 0) index = i;
        }
    }
}
