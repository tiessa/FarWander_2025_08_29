using UnityEngine;

namespace TJNK.Farwander.Systems
{
    public static class KeybindsVI
    {
        // Returns (dx,dy) for VI keys; (0,0) if none
        public static Vector2Int ReadMoveKey()
        {
            if (Input.GetKeyDown(KeyCode.H)) return new Vector2Int(-1, 0);
            if (Input.GetKeyDown(KeyCode.L)) return new Vector2Int(1, 0);
            if (Input.GetKeyDown(KeyCode.J)) return new Vector2Int(0, -1);
            if (Input.GetKeyDown(KeyCode.K)) return new Vector2Int(0, 1);
            if (Input.GetKeyDown(KeyCode.Y)) return new Vector2Int(-1, 1);
            if (Input.GetKeyDown(KeyCode.U)) return new Vector2Int(1, 1);
            if (Input.GetKeyDown(KeyCode.B)) return new Vector2Int(-1, -1);
            if (Input.GetKeyDown(KeyCode.N)) return new Vector2Int(1, -1);
            return Vector2Int.zero;
        }
    }
}
