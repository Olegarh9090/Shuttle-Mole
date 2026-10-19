using UnityEngine;

public class OreData : MonoBehaviour
{
    [Tooltip("Название ресурса (например, Золото, Железо)")]
    public string oreType = "Iron"; 
    
    [Tooltip("Базовый приоритет: чем больше число, тем важнее руда")]
    public int basePriority = 1; 
}