using UnityEngine;
using TJNK.Farwander.Items;

namespace TJNK.Farwander.Entities
{
    public enum Allegiance { Player, Friendly, Hostile, Neutral }

    public class Actor : MonoBehaviour
    {
        public Allegiance Allegiance;
        public Vector2Int Pos;
        public Stats Stats = new();
        public Inventory Inventory = new();
        public bool IsAIControlled = false;

        public bool IsAlive => Stats.IsAlive;

        public void SetPosition(Vector2Int p)
        {
            Pos = p;
            transform.position = new Vector3(p.x + 0.5f, p.y + 0.5f, 0);
        }
    }
}
