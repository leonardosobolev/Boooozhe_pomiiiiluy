using UnityEngine;
public enum ItemType { Sword, Armor, Potion, Key }

[CreateAssetMenu(fileName = "NewItem", menuName = "GameData/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("Основна інформація")]
    public string itemName;
    public string description;
    public Sprite icon;
    public ItemType itemType;

    [Header("Характеристики")]
    public int value;           
    public bool isStackable;

    [Header("Звук")]
    public AudioClip pickupSound;
}