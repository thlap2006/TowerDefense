using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
public class EnemyData : ScriptableObject
{
    public float lives = 5f;
    public int damage = 1;
    public float speed = 3f;
    public float resourceReward = 10f;
}