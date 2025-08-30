namespace TJNK.Farwander.Entities
{
    public class Stats
    {
        public int MaxHP = 20;
        public int HP = 20;
        public int MaxMana = 10;
        public int Mana = 10;
        public int Str = 10;
        public int Dex = 10;
        public int Int = 10;

        public bool IsAlive => HP > 0;
    }
}
