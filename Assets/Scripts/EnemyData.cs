using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "GameData/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Основні характеристики")]
    public string enemyName;
    public int health;
    public float speed;
    public int damage;

    [Header("Візуал")]
    public Sprite enemySprite;
    public Color enemyColor = Color.white;
}
