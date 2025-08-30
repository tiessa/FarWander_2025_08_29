using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TJNK.Farwander
{
    using TJNK.Farwander.World;
    using TJNK.Farwander.Entities;
    using TJNK.Farwander.Systems;
    using TJNK.Farwander.Items;
    using TJNK.Farwander.UI;

    public class GameBootstrap : MonoBehaviour
    {
        Grid grid;
        Tilemap groundTM;
        Tilemap fogTM;
        Camera cam;

        WorldGenerator world;
        HashSet<(int,int)> visible = new();
        HashSet<(int,int)> known = new();

        TurnManager turns = new();
        Actor player;
        List<Actor> enemies = new();

        // simple sprite cache
        Dictionary<string, Sprite> spriteCache = new();

        // UI
        UIManager ui;

        public void Awake()
        {
            Application.targetFrameRate = 60;

            // Create Grid + Tilemaps
            var gridGO = new GameObject("Grid", typeof(Grid));
            grid = gridGO.GetComponent<Grid>();
            grid.cellSize = new Vector3(1,1,0);

            groundTM = new GameObject("Ground", typeof(Tilemap), typeof(TilemapRenderer)).GetComponent<Tilemap>();
            groundTM.transform.SetParent(gridGO.transform);
            groundTM.GetComponent<TilemapRenderer>().sortingOrder = 0;

            fogTM = new GameObject("Fog", typeof(Tilemap), typeof(TilemapRenderer)).GetComponent<Tilemap>();
            fogTM.transform.SetParent(gridGO.transform);
            var fogR = fogTM.GetComponent<TilemapRenderer>();
            fogR.sortingOrder = 10;

            // Camera
            var camGO = new GameObject("Main Camera", typeof(Camera));
            cam = camGO.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 8; // ~15x15 tiles
            cam.transform.position = new Vector3(0,0,-10);
            cam.tag = "MainCamera";

            // EventSystem for UI
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            // Load sprites from Resources/TJNK/Sprites/...
            LoadSprite("Tiles/grass");
            LoadSprite("Tiles/dirt");
            LoadSprite("Tiles/stone");
            LoadSprite("Tiles/sand");
            LoadSprite("Tiles/water");
            LoadSprite("Tiles/black");
            LoadSprite("Tiles/gray");
            LoadSprite("Entities/player");
            LoadSprite("Entities/kobold");
            LoadSprite("Entities/skeleton");
            LoadSprite("Entities/spider");
            LoadSprite("Entities/rabbit");
            LoadSprite("Entities/fox");
            LoadSprite("Items/potion_red");
            LoadSprite("Items/bow");
            LoadSprite("Items/arrow");

            // Generate world
            int seed = Random.Range(0, int.MaxValue);
            world = new WorldGenerator(GameConstants.MapSize, 10f, seed);
            world.Generate();

            // Build tiles
            var tGrass = ScriptableObject.CreateInstance<Tile>();
            tGrass.sprite = spriteCache["Tiles/grass"];
            var tDirt = ScriptableObject.CreateInstance<Tile>();
            tDirt.sprite = spriteCache["Tiles/dirt"];
            var tStone = ScriptableObject.CreateInstance<Tile>();
            tStone.sprite = spriteCache["Tiles/stone"];
            var tSand = ScriptableObject.CreateInstance<Tile>();
            tSand.sprite = spriteCache["Tiles/sand"];
            var tWater = ScriptableObject.CreateInstance<Tile>();
            tWater.sprite = spriteCache["Tiles/water"];

            for (int y = 0; y < GameConstants.MapSize; y++)
            {
                for (int x = 0; x < GameConstants.MapSize; x++)
                {
                    var t = world.Tiles[x,y];
                    Tile tile = tGrass;
                    if (t == World.TileType.Dirt) tile = tDirt;
                    else if (t == World.TileType.Stone) tile = tStone;
                    else if (t == World.TileType.Sand) tile = tSand;
                    else if (t == World.TileType.Water) tile = tWater;
                    groundTM.SetTile(new Vector3Int(x, y, 0), tile);
                }
            }

            // Create player
            var playerGO = new GameObject("Player", typeof(Actor), typeof(SpriteRenderer), typeof(PlayerController));
            player = playerGO.GetComponent<Actor>();
            player.Allegiance = Allegiance.Player;
            player.IsAIControlled = false;
            player.GetComponent<SpriteRenderer>().sprite = spriteCache["Entities/player"];
            player.GetComponent<SpriteRenderer>().sortingOrder = 5;
            var start = new Vector2Int(GameConstants.MapSize/2, GameConstants.MapSize/2);
            player.SetPosition(start);
            turns.AddActor(player);
            turns.ResetIndexTo(player);

            // Spawn some enemies + critters
            SpawnEnemy("kobold", Allegiance.Hostile, 25);
            SpawnEnemy("skeleton", Allegiance.Hostile, 25);
            SpawnEnemy("spider", Allegiance.Hostile, 25);
            SpawnEnemy("rabbit", Allegiance.Friendly, 30);
            SpawnEnemy("fox", Allegiance.Neutral, 15);

            // Some items near player
            DropItem(new Vector2Int(start.x+1,start.y), new Items.Item{ Id="potion_red", Name="Healing Potion", Type=Items.ItemType.Consumable, Usable=true, UseEffect="Heal:8", SpriteId="Items/potion_red"});
            DropItem(new Vector2Int(start.x+2,start.y), new Items.Item{ Id="bow", Name="Short Bow", Type=Items.ItemType.Weapon, Slot=Items.EquipSlot.MainHand, SpriteId="Items/bow"});
            DropItem(new Vector2Int(start.x+2,start.y+1), new Items.Item{ Id="arrow", Name="Arrows", Type=Items.ItemType.Ammo, SpriteId="Items/arrow", Power=20});

            // UI
            ui = new GameObject("UI").AddComponent<UIManager>();
            ui.Init(player, turns, spriteCache);

            // First FOV
            RecomputeFOV();
            CenterCamera();
        }

        void LoadSprite(string path)
        {
            var tex = Resources.Load<Texture2D>("TJNK/Sprites/" + path);
            if (tex == null) { Debug.LogWarning("Missing sprite tex " + path); return; }
            var sp = Sprite.Create(tex, new Rect(0,0,tex.width,tex.height), new Vector2(0.5f,0.5f), GameConstants.PPU);
            spriteCache[path] = sp;
        }

        void CenterCamera() => cam.transform.position = new Vector3(player.Pos.x + 0.5f, player.Pos.y + 0.5f, -10);

        public void RecomputeFOV()
        {
            var vis = new HashSet<(int,int)>();
            FOV.Compute(player.Pos.x, player.Pos.y, GameConstants.DefaultFovRadius, GameConstants.MapSize,
                (x,y) => world.BlocksVision(x,y),
                vis);

            visible = vis;
            foreach (var v in visible) known.Add(v);
            RefreshFogTiles();
        }

        void RefreshFogTiles()
        {
            var tBlack = ScriptableObject.CreateInstance<Tile>();
            tBlack.sprite = spriteCache["Tiles/black"];
            var tGray = ScriptableObject.CreateInstance<Tile>();
            tGray.sprite = spriteCache["Tiles/gray"];

            fogTM.ClearAllTiles();
            // Unseen are black — but drawing 1024^2 would be heavy.
            // Instead draw only "seen but not visible" as gray overlay, and rely on camera clear color = black beyond map.
            for (int y = 0; y < GameConstants.MapSize; y++)
            {
                for (int x = 0; x < GameConstants.MapSize; x++)
                {
                    var pos = (x,y);
                    if (visible.Contains(pos)) continue;
                    if (known.Contains(pos))
                    {
                        fogTM.SetTile(new Vector3Int(x,y,0), tGray);
                    }
                    else
                    {
                        // leave as background; unseen feels black
                    }
                }
            }
        }

        void SpawnEnemy(string spriteName, Allegiance allegiance, int count)
        {
            var spriteKey = "Entities/" + spriteName;
            for (int i = 0; i < count; i++)
            {
                var e = new GameObject(spriteName, typeof(Actor), typeof(SpriteRenderer), typeof(SimpleAI));
                var a = e.GetComponent<Actor>();
                a.Allegiance = allegiance;
                a.IsAIControlled = true;
                e.GetComponent<SpriteRenderer>().sprite = spriteCache[spriteKey];
                e.GetComponent<SpriteRenderer>().sortingOrder = 4;
                var pos = new Vector2Int(Random.Range(10, GameConstants.MapSize-10), Random.Range(10, GameConstants.MapSize-10));
                a.SetPosition(pos);
                turns.AddActor(a);
                enemies.Add(a);
            }
        }

        void DropItem(Vector2Int pos, Items.Item item)
        {
            var go = new GameObject("Item:" + item.Name, typeof(SpriteRenderer), typeof(WorldItem));
            go.GetComponent<SpriteRenderer>().sprite = spriteCache[item.SpriteId];
            go.GetComponent<SpriteRenderer>().sortingOrder = 3;
            go.transform.position = new Vector3(pos.x + 0.5f, pos.y + 0.5f, 0);
            go.GetComponent<WorldItem>().Item = item;
        }

        public bool IsVisible(int x, int y) => visible.Contains((x,y));
        public bool IsKnown(int x, int y) => known.Contains((x,y));

        public bool BlocksMovement(int x, int y) => world.BlocksMovement(x,y);
        public bool BlocksVision(int x, int y) => world.BlocksVision(x,y);

        void Update()
        {
            // Follow camera each frame
            CenterCamera();
        }
    }

    // Player Controller
    public class PlayerController : MonoBehaviour
    {
        Actor actor;
        GameBootstrap game;
        TurnManager turns;
        UIManager ui;

        void Start()
        {
            actor = GetComponent<Actor>();
            game = FindObjectOfType<GameBootstrap>();
            turns = typeof(GameBootstrap).GetField("turns", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(game) as TurnManager;
            ui = FindObjectOfType<UIManager>();
        }

        void Update()
        {
            if (turns.Current != actor) return; // not your turn

            // UI toggles
            if (Input.GetKeyDown(KeyCode.I)) ui.ToggleInventory();
            if (Input.GetKeyDown(KeyCode.P)) ui.ToggleSpellbook();

            // Pickup
            if (Input.GetKeyDown(KeyCode.G)) { ui.PickupAllAt(actor.Pos); return; }

            // Targeting active?
            if (ui.InTargetingMode)
            {
                ui.UpdateTargeting();
                return;
            }

            // Bow targeting
            if (Input.GetKeyDown(KeyCode.T))
            {
                if (ui.BeginBowTargeting()) return;
            }

            // Action bar (1..0)
            for (int i = 0; i < 10; i++)
            {
                var key = KeyCode.Alpha1 + i;
                if (Input.GetKeyDown(key))
                {
                    if (ui.TryActivateActionSlot(i)) { EndTurn(); return; }
                }
            }

            // Movement / bump attack
            var delta = Systems.KeybindsVI.ReadMoveKey();
            if (delta != Vector2Int.zero)
            {
                var dest = actor.Pos + delta;
                // bump attack: find any actor there
                foreach (var other in FindObjectsOfType<Actor>())
                {
                    if (other == actor) continue;
                    if (other.Pos == dest && other.IsAlive)
                    {
                        Systems.Combat.BumpAttack(actor, other);
                        if (!other.IsAlive) Destroy(other.gameObject);
                        EndTurn();
                        return;
                    }
                }
                // move if free and not blocked
                if (!game.BlocksMovement(dest.x, dest.y))
                {
                    actor.SetPosition(dest);
                    game.RecomputeFOV();
                    EndTurn();
                    return;
                }
            }
        }

        void EndTurn()
        {
            turns.RemoveDead();
            turns.Next();
        }
    }

    // AI
    public class SimpleAI : MonoBehaviour
    {
        Actor self;
        GameBootstrap game;
        TurnManager turns;

        void Start()
        {
            self = GetComponent<Actor>();
            game = FindObjectOfType<GameBootstrap>();
            turns = typeof(GameBootstrap).GetField("turns", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(game) as TurnManager;
        }

        void Update()
        {
            if (turns.Current != self) return;
            if (!self.IsAlive) { turns.Next(); return; }

            var player = FindObjectOfType<PlayerController>()?.GetComponent<Actor>();
            if (player == null) { turns.Next(); return; }

            var delta = player.Pos - self.Pos;
            int ax = Mathf.Clamp(delta.x, -1, 1);
            int ay = Mathf.Clamp(delta.y, -1, 1);

            // if adjacent -> attack
            if (Mathf.Abs(delta.x) <= 1 && Mathf.Abs(delta.y) <= 1)
            {
                Systems.Combat.BumpAttack(self, player);
                turns.Next();
                return;
            }

            // else wander toward player if visible, otherwise random
            Vector2Int step = Vector2Int.zero;
            if (Mathf.Abs(delta.x) + Mathf.Abs(delta.y) < 12)
            {
                step = new Vector2Int(ax, ay);
            }
            else
            {
                step = new Vector2Int(Random.Range(-1,2), Random.Range(-1,2));
            }

            var dest = self.Pos + step;
            if (!game.BlocksMovement(dest.x, dest.y))
            {
                self.SetPosition(dest);
            }
            turns.Next();
        }
    }

    // World item holder
    public class WorldItem : MonoBehaviour
    {
        public Items.Item Item;
    }
}
