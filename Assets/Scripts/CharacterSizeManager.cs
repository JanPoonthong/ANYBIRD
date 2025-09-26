using UnityEngine;

public class CharacterSizeManager : MonoBehaviour
{
    [Header("Character Size Settings")]
    [Tooltip("Size multiplier for bird characters")]
    [Range(0.1f, 3f)]
    public float birdSizeMultiplier = 1f;
    
    [Tooltip("Size multiplier for enemy characters")]
    [Range(0.1f, 3f)]
    public float enemySizeMultiplier = 1.2f;
    
    [Header("Collider Adjustments")]
    [Tooltip("Adjust collider radius based on size")]
    public bool adjustColliders = true;
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    void Start()
    {
        ApplyCharacterSizes();
    }
    
    public void ApplyCharacterSizes()
    {
        // Find and resize all birds
        GameObject[] birds = GameObject.FindGameObjectsWithTag("Bird");
        foreach (GameObject bird in birds)
        {
            ResizeCharacter(bird, birdSizeMultiplier, "Bird");
        }
        
        // Find and resize all enemies (pigs)
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Pig");
        foreach (GameObject enemy in enemies)
        {
            ResizeCharacter(enemy, enemySizeMultiplier, "Enemy");
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"Resized {birds.Length} birds and {enemies.Length} enemies");
        }
    }
    
    void ResizeCharacter(GameObject character, float sizeMultiplier, string characterType)
    {
        // Scale the character
        character.transform.localScale = Vector3.one * sizeMultiplier;
        
        // Adjust collider if enabled
        if (adjustColliders)
        {
            CircleCollider2D collider = character.GetComponent<CircleCollider2D>();
            if (collider != null)
            {
                // Adjust collider radius based on size
                float baseRadius = characterType == "Bird" ? 0.235f : 0.426f;
                collider.radius = baseRadius * sizeMultiplier;
                
                if (showDebugInfo)
                {
                    Debug.Log($"Adjusted {characterType} collider radius to {collider.radius}");
                }
            }
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"Resized {characterType} to scale {sizeMultiplier}");
        }
    }
    
    // Method to reset all characters to default size
    public void ResetToDefaultSizes()
    {
        birdSizeMultiplier = 1f;
        enemySizeMultiplier = 1.2f;
        ApplyCharacterSizes();
    }
    
    // Method to make characters bigger
    public void MakeCharactersBigger()
    {
        birdSizeMultiplier = Mathf.Min(birdSizeMultiplier + 0.2f, 3f);
        enemySizeMultiplier = Mathf.Min(enemySizeMultiplier + 0.2f, 3f);
        ApplyCharacterSizes();
    }
    
    // Method to make characters smaller
    public void MakeCharactersSmaller()
    {
        birdSizeMultiplier = Mathf.Max(birdSizeMultiplier - 0.2f, 0.1f);
        enemySizeMultiplier = Mathf.Max(enemySizeMultiplier - 0.2f, 0.1f);
        ApplyCharacterSizes();
    }
}
