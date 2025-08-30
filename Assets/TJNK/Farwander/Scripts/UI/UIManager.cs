using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TJNK.Farwander.UI
{
    using TJNK.Farwander.Entities;
    using TJNK.Farwander.Items;
    using TJNK.Farwander.Systems;

    public class UIManager : MonoBehaviour
    {
        Actor player;
        Systems.TurnManager turns;
        Dictionary<string, Sprite> sprites;

        Canvas canvas;
        GameObject invPanel;
        GameObject spellPanel;
        Text hpManaText;
        GameObject actionBar;
        Button[] actionButtons = new Button[10];
        string[] boundActions = new string[10]; // e.g., "spell:MagicMissile", "use:potion_red"

        // Targeting
        public bool InTargetingMode { get; private set; }
        Vector2Int targetPos;
        string pendingAction; // "spell:MagicMissile" or "bow"
        Text targetingText;

        public void Init(Actor player, Systems.TurnManager turns, Dictionary<string, Sprite> sprites)
        {
            this.player = player;
            this.turns = turns;
            this.sprites = sprites;

            BuildCanvas();
            BuildHUD();
            BuildInventoryPanel();
            BuildSpellbookPanel();
            BuildActionBar();
        }

        void BuildCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform);
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var cs = go.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920,1080);
            cs.matchWidthOrHeight = 0.5f;
        }

        void BuildHUD()
        {
            var hpGo = new GameObject("HPMana", typeof(Text));
            hpGo.transform.SetParent(canvas.transform);
            var t = hpGo.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = 18;
            t.color = Color.white;
            t.alignment = TextAnchor.UpperLeft;
            var rt = t.rectTransform;
            rt.anchorMin = new Vector2(0,1);
            rt.anchorMax = new Vector2(0,1);
            rt.pivot = new Vector2(0,1);
            rt.anchoredPosition = new Vector2(10,-10);
            rt.sizeDelta = new Vector2(400,30);
            hpManaText = t;

            var tarGo = new GameObject("TargetingText", typeof(Text));
            tarGo.transform.SetParent(canvas.transform);
            var tt = tarGo.GetComponent<Text>();
            tt.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            tt.fontSize = 18;
            tt.color = Color.cyan;
            tt.alignment = TextAnchor.UpperCenter;
            var rtt = tt.rectTransform;
            rtt.anchorMin = new Vector2(0.5f,1);
            rtt.anchorMax = new Vector2(0.5f,1);
            rtt.pivot = new Vector2(0.5f,1);
            rtt.anchoredPosition = new Vector2(0,-10);
            rtt.sizeDelta = new Vector2(600,30);
            targetingText = tt;
            targetingText.text = "";
        }

        void BuildInventoryPanel()
        {
            invPanel = new GameObject("InventoryPanel", typeof(Image));
            invPanel.transform.SetParent(canvas.transform);
            var img = invPanel.GetComponent<Image>();
            img.color = new Color(0,0,0,0.7f);
            var rt = img.rectTransform;
            rt.anchorMin = new Vector2(1,0.5f);
            rt.anchorMax = new Vector2(1,0.5f);
            rt.pivot = new Vector2(1,0.5f);
            rt.anchoredPosition = new Vector2(-20,0);
            rt.sizeDelta = new Vector2(420, 600);
            invPanel.SetActive(false);

            // Items list
            var title = CreateText(invPanel.transform, "Inventory", 22, TextAnchor.UpperLeft, new Vector2(10,-10), new Vector2(200,30));
            CreateText(invPanel.transform, "Click item then press E=Equip, X=Drop, 1-0=Bind", 14, TextAnchor.UpperLeft, new Vector2(10,-40), new Vector2(400,30));

            var list = new GameObject("ItemList", typeof(VerticalLayoutGroup));
            list.transform.SetParent(invPanel.transform);
            var layout = list.GetComponent<VerticalLayoutGroup>();
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.spacing = 4;
            var lrt = (list.transform as RectTransform);
            lrt.anchorMin = new Vector2(0,1);
            lrt.anchorMax = new Vector2(1,1);
            lrt.pivot = new Vector2(0.5f,1);
            lrt.anchoredPosition = new Vector2(0,-70);
            lrt.sizeDelta = new Vector2(-20, -80);

            // We'll populate dynamically each time it opens
        }

        void BuildSpellbookPanel()
        {
            spellPanel = new GameObject("SpellPanel", typeof(Image));
            spellPanel.transform.SetParent(canvas.transform);
            var img = spellPanel.GetComponent<Image>();
            img.color = new Color(0,0,0,0.7f);
            var rt = img.rectTransform;
            rt.anchorMin = new Vector2(0,0.5f);
            rt.anchorMax = new Vector2(0,0.5f);
            rt.pivot = new Vector2(0,0.5f);
            rt.anchoredPosition = new Vector2(20,0);
            rt.sizeDelta = new Vector2(420, 400);
            spellPanel.SetActive(false);

            CreateText(spellPanel.transform, "Spellbook", 22, TextAnchor.UpperLeft, new Vector2(10,-10), new Vector2(200,30));
            CreateText(spellPanel.transform, "Click a spell, then press 1-0 to bind", 14, TextAnchor.UpperLeft, new Vector2(10,-40), new Vector2(360,30));

            var list = new GameObject("SpellList", typeof(VerticalLayoutGroup));
            list.transform.SetParent(spellPanel.transform);
            var layout = list.GetComponent<VerticalLayoutGroup>();
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.spacing = 4;
            var lrt = (list.transform as RectTransform);
            lrt.anchorMin = new Vector2(0,1);
            lrt.anchorMax = new Vector2(1,1);
            lrt.pivot = new Vector2(0.5f,1);
            lrt.anchoredPosition = new Vector2(0,-70);
            lrt.sizeDelta = new Vector2(-20, -80);
        }

        void BuildActionBar()
        {
            actionBar = new GameObject("ActionBar", typeof(Image));
            actionBar.transform.SetParent(canvas.transform);
            var img = actionBar.GetComponent<Image>();
            img.color = new Color(0,0,0,0.5f);
            var rt = img.rectTransform;
            rt.anchorMin = new Vector2(0.5f,0);
            rt.anchorMax = new Vector2(0.5f,0);
            rt.pivot = new Vector2(0.5f,0);
            rt.anchoredPosition = new Vector2(0,10);
            rt.sizeDelta = new Vector2(800, 80);

            var grid = new GameObject("Slots", typeof(GridLayoutGroup));
            grid.transform.SetParent(actionBar.transform);
            var gl = grid.GetComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(64,64);
            gl.spacing = new Vector2(4,4);
            var grt = (grid.transform as RectTransform);
            grt.anchorMin = new Vector2(0.5f,0.5f);
            grt.anchorMax = new Vector2(0.5f,0.5f);
            grt.pivot = new Vector2(0.5f,0.5f);
            grt.anchoredPosition = new Vector2(0, 36);
            grt.sizeDelta = new Vector2(780, 72);

            for (int i = 0; i < 10; i++)
            {
                var bgo = new GameObject("Slot"+i, typeof(Button), typeof(Image));
                bgo.transform.SetParent(grid.transform);
                var img2 = bgo.GetComponent<Image>();
                img2.color = new Color(0.1f,0.1f,0.1f,1);
                var btn = bgo.GetComponent<Button>();
                int idx = i;
                btn.onClick.AddListener(()=>{});
                actionButtons[i] = btn;

                // hotkey overlay
                var hk = CreateText(bgo.transform, (i==9?"0":(i+1).ToString() ), 12, TextAnchor.LowerRight, new Vector2(-4,4), new Vector2(20,16));
                hk.color = Color.gray;
            }
        }

        Text CreateText(Transform parent, string text, int size, TextAnchor anchor, Vector2 anchored, Vector2 dims)
        {
            var go = new GameObject("Text", typeof(Text));
            go.transform.SetParent(parent);
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = size;
            t.text = text;
            t.alignment = anchor;
            var rt = t.rectTransform;
            rt.anchorMin = new Vector2(0,1);
            rt.anchorMax = new Vector2(0,1);
            rt.pivot = new Vector2(0,1);
            rt.anchoredPosition = anchored;
            rt.sizeDelta = dims;
            t.color = Color.white;
            return t;
        }

        public void ToggleInventory()
        {
            invPanel.SetActive(!invPanel.activeSelf);
            if (invPanel.activeSelf) RefreshInventory();
        }

        void RefreshInventory()
        {
            var list = invPanel.transform.Find("ItemList");
            foreach (Transform c in list) Destroy(c.gameObject);
            foreach (var it in player.Inventory.Items)
            {
                var row = new GameObject(it.Name, typeof(Button), typeof(Image));
                row.transform.SetParent(list);
                var img = row.GetComponent<Image>();
                img.color = new Color(0.2f,0.2f,0.2f,1);
                var btn = row.GetComponent<Button>();
                btn.onClick.AddListener(()=>{
                    // select this item; we bind keys in Update while panel open
                    selectedItem = it;
                });
                CreateText(row.transform, it.Name, 16, TextAnchor.MiddleLeft, new Vector2(6,-6), new Vector2(360,28));
            }
        }

        public void ToggleSpellbook()
        {
            spellPanel.SetActive(!spellPanel.activeSelf);
            if (spellPanel.activeSelf) RefreshSpellbook();
        }

        void RefreshSpellbook()
        {
            var list = spellPanel.transform.Find("SpellList");
            foreach (Transform c in list) Destroy(c.gameObject);
            foreach (var s in new[]{ "Heal", "MagicMissile", "Strength" })
            {
                var row = new GameObject(s, typeof(Button), typeof(Image));
                row.transform.SetParent(list);
                var img = row.GetComponent<Image>();
                img.color = new Color(0.2f,0.2f,0.2f,1);
                var btn = row.GetComponent<Button>();
                btn.onClick.AddListener(()=> selectedSpell = s );
                CreateText(row.transform, s, 16, TextAnchor.MiddleLeft, new Vector2(6,-6), new Vector2(360,28));
            }
        }

        Item selectedItem;
        string selectedSpell;

        void Update()
        {
            if (player == null) return;
            hpManaText.text = $"HP {player.Stats.HP}/{player.Stats.MaxHP}   Mana {player.Stats.Mana}/{player.Stats.MaxMana}";

            // Inventory keybinds when panel open
            if (invPanel.activeSelf && selectedItem != null)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (selectedItem.Slot != EquipSlot.None) player.Inventory.Equip(selectedItem);
                    selectedItem = null; RefreshInventory();
                }
                else if (Input.GetKeyDown(KeyCode.X))
                {
                    player.Inventory.Remove(selectedItem);
                    // drop on ground
                    var go = new GameObject("Item:" + selectedItem.Name, typeof(SpriteRenderer), typeof(TJNK.Farwander.WorldItem));
                    if (sprites.TryGetValue(selectedItem.SpriteId, out var sp))
                        go.GetComponent<SpriteRenderer>().sprite = sp;
                    go.transform.position = new Vector3(player.Pos.x + 0.5f, player.Pos.y + 0.5f, 0);
                    go.GetComponent<TJNK.Farwander.WorldItem>().Item = selectedItem;
                    selectedItem = null; RefreshInventory();
                }
                else
                {
                    for (int i = 0; i < 10; i++)
                    {
                        if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                        {
                            boundActions[i] = selectedItem.Usable ? $"use:{selectedItem.Id}" : $"equip:{selectedItem.Id}";
                            selectedItem = null; RefreshInventory();
                        }
                    }
                }
            }

            // Spellbook binding
            if (spellPanel.activeSelf && !string.IsNullOrEmpty(selectedSpell))
            {
                for (int i = 0; i < 10; i++)
                {
                    if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                    {
                        boundActions[i] = $"spell:{selectedSpell}";
                        selectedSpell = null; RefreshSpellbook();
                    }
                }
            }
        }

        public bool TryActivateActionSlot(int index)
        {
            var act = boundActions[index];
            if (string.IsNullOrEmpty(act)) return false;

            if (act.StartsWith("spell:"))
            {
                var id = act.Substring("spell:".Length);
                if (id == "Heal") { if (player.Stats.Mana >= 2) { player.Stats.Mana -= 2; player.Stats.HP = Mathf.Min(player.Stats.MaxHP, player.Stats.HP + 6); } return true; }
                if (id == "Strength") { if (player.Stats.Mana >= 2) { player.Stats.Mana -= 2; player.Stats.Str += 2; } return true; }
                if (id == "MagicMissile") { BeginTargeting("spell:MagicMissile"); return false; } // wait for confirm
            }
            else if (act.StartsWith("use:"))
            {
                var id = act.Substring("use:".Length);
                // rudimentary: search inventory
                var it = player.Inventory.Items.Find(i => i.Id == id);
                if (it != null)
                {
                    if (it.UseEffect.StartsWith("Heal:"))
                    {
                        if (int.TryParse(it.UseEffect.Split(':')[1], out int heal))
                        {
                            player.Stats.HP = Mathf.Min(player.Stats.MaxHP, player.Stats.HP + heal);
                            player.Inventory.Remove(it);
                            return true;
                        }
                    }
                }
            }
            else if (act == "bow")
            {
                BeginBowTargeting();
                return false;
            }
            return false;
        }

        public bool BeginBowTargeting()
        {
            // must have bow equipped?
            BeginTargeting("bow");
            return true;
        }

        void BeginTargeting(string action)
        {
            InTargetingMode = true;
            pendingAction = action;
            targetPos = player.Pos;
            targetingText.text = "Targeting: " + action + "  Use VI keys, '.' confirm, Esc cancel";
        }

        public void UpdateTargeting()
        {
            // movement of cursor
            var delta = KeybindsVI.ReadMoveKey();
            if (delta != Vector2Int.zero) targetPos += delta;

            if (Input.GetKeyDown(KeyCode.Period))
            {
                // fire action
                if (pendingAction == "bow" || pendingAction == "spell:MagicMissile")
                {
                    // find actor at target
                    foreach (var a in GameObject.FindObjectsOfType<Actor>())
                    {
                        if (a == player || !a.IsAlive) continue;
                        if (a.Pos == targetPos)
                        {
                            // no mana for bow; missile costs 2
                            if (pendingAction == "spell:MagicMissile")
                            {
                                if (player.Stats.Mana < 2) break;
                                player.Stats.Mana -= 2;
                            }
                            // deal flat damage
                            a.Stats.HP -= 5;
                            if (a.Stats.HP <= 0) { a.Stats.HP = 0; GameObject.Destroy(a.gameObject); }
                            break;
                        }
                    }
                    EndTargeting();
                    // consume turn
                    turns.Next();
                }
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                EndTargeting();
            }
        }

        void EndTargeting()
        {
            InTargetingMode = false;
            targetingText.text = "";
            pendingAction = null;
        }

        public void PickupAllAt(Vector2Int pos)
        {
            foreach (var wi in GameObject.FindObjectsOfType<TJNK.Farwander.WorldItem>())
            {
                var wpos = wi.transform.position;
                if (Mathf.FloorToInt(wpos.x) == pos.x && Mathf.FloorToInt(wpos.y) == pos.y)
                {
                    player.Inventory.Add(wi.Item);
                    GameObject.Destroy(wi.gameObject);
                }
            }
        }
    }
}
