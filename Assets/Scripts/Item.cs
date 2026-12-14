using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Item : MonoBehaviour
{
    public enum Type
    {
        Attack,
        Stamina,
        Defense,
    }

    public float value;
    public float level;
    public Type type;
    private Image _image;
    public Image Image { get { return _image; } }

    private InventorySystem _inventory;

    public bool _isActive;

    [Header("Different sprites")]
    [SerializeField] private List<Color> _colors;
    [SerializeField] private TMP_Text _levelText;

    void Awake()
    {
        _colors = new List<Color>();
        _image = GetComponent<Image>();
        _isActive = false;
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OnItemClicked);
        }
    }

    public Item SpawnThisItem(InventorySystem inventory, Transform contentParent, Type type, float level)
    {
        Debug.Log(level);
        Item spawnedItem = Instantiate(this, contentParent);
        spawnedItem._inventory = inventory;
        if (spawnedItem._image != null && (int)type < _colors.Count)
        {
            spawnedItem._image.color = _colors[(int)type];
        }
        spawnedItem.type = type;
        spawnedItem.level = level;
        spawnedItem.value = level * 10;
        if (spawnedItem._levelText != null)
        {
            spawnedItem._levelText.text = $"{type}:\tLv.{level}";
        }
        return spawnedItem;
    }

    public void OnItemClicked()
    {
        if (_inventory != null)
        {
            _inventory.EquipItem(this);
        }
    }
}
