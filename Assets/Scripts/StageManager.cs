using UnityEngine;
using Assets.Scripts;

public class StageManager : MonoBehaviour
{
    [Header("Stage Configuration")]
    public int currentStage = 2;
    
    [Header("Debug")]
    public bool debugMode = true;
    
    [Header("Background Elements")]
    public GameObject[] backgroundLayers;
    public Color skyboxColor = Color.blue;
    
    [Header("Stage-Specific Colors")]
    public Color stage1SkyColor = new Color(0.5f, 0.8f, 1f); // Light blue
    public Color stage2SkyColor = new Color(1f, 0.4f, 0.1f); // Bright orange sunset
    
    void Start()
    {
        SetupStage();
    }
    
    public void SetupStage()
    {
        if (debugMode) Debug.Log("Setting up Stage " + currentStage);
        
        // Set camera background color based on stage
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            if (currentStage == 1)
            {
                mainCamera.backgroundColor = stage1SkyColor;
                if (debugMode) Debug.Log("Applied Stage 1 sky color: " + stage1SkyColor);
            }
            else if (currentStage == 2)
            {
                mainCamera.backgroundColor = stage2SkyColor;
                if (debugMode) Debug.Log("Applied Stage 2 sky color: " + stage2SkyColor);
            }
        }
        
        // Reset all objects to original colors first
        ResetToOriginalColors();
        
        // Apply stage-specific modifications
        ApplyStageModifications();
    }
    
    void ResetToOriginalColors()
    {
        if (debugMode) Debug.Log("Resetting to original colors");
        
        // Reset backgrounds
        GameObject bg1 = GameObject.Find("Background-1");
        GameObject bg2 = GameObject.Find("Background-2");
        GameObject bg0 = GameObject.Find("Background0");
        
        if (bg1 != null)
        {
            SpriteRenderer sr = bg1.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.white;
        }
        
        if (bg2 != null)
        {
            SpriteRenderer sr = bg2.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.white;
        }
        
        if (bg0 != null)
        {
            SpriteRenderer sr = bg0.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.white;
        }
        
        // Reset floor
        GameObject floor = GameObject.Find("Floor");
        if (floor != null)
        {
            SpriteRenderer sr = floor.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = Color.white;
        }
        
        // Reset EnemyBuilding
        GameObject enemyBuilding = GameObject.Find("EnemyBuilding");
        if (enemyBuilding != null)
        {
            SpriteRenderer[] srs = enemyBuilding.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in srs)
            {
                if (sr != null) sr.color = Color.white;
            }
        }
        
        // Reset slingshot
        GameObject slingshot = GameObject.Find("slingshot");
        if (slingshot != null)
        {
            SpriteRenderer[] srs = slingshot.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in srs)
            {
                if (sr != null) sr.color = Color.white;
            }
        }
    }
    
    void ApplyStageModifications()
    {
        if (currentStage == 2)
        {
            if (debugMode) Debug.Log("Applying Stage 2 modifications");
            // Stage 2 modifications
            ModifyBackgroundsForStage2();
            ModifyObjectColorsForStage2();
        }
        else
        {
            if (debugMode) Debug.Log("Stage 1 - keeping original colors");
        }
    }
    
    void ModifyBackgroundsForStage2()
    {
        if (debugMode) Debug.Log("Modifying backgrounds for Stage 2");
        
        // Modify specific background objects by name
        GameObject bg1 = GameObject.Find("Background-1");
        GameObject bg2 = GameObject.Find("Background-2");
        GameObject bg0 = GameObject.Find("Background0");
        
        if (bg1 != null)
        {
            SpriteRenderer sr = bg1.GetComponent<SpriteRenderer>();
            if (sr != null) 
            {
                sr.color = new Color(1f, 0.3f, 0f); // Bright red-orange
                if (debugMode) Debug.Log("Changed Background-1 to bright red-orange");
            }
        }
        else
        {
            if (debugMode) Debug.Log("Background-1 not found!");
        }
        
        if (bg2 != null)
        {
            SpriteRenderer sr = bg2.GetComponent<SpriteRenderer>();
            if (sr != null) 
            {
                sr.color = new Color(0.8f, 0.2f, 0f); // Dark red
                if (debugMode) Debug.Log("Changed Background-2 to dark red");
            }
        }
        else
        {
            if (debugMode) Debug.Log("Background-2 not found!");
        }
        
        if (bg0 != null)
        {
            SpriteRenderer sr = bg0.GetComponent<SpriteRenderer>();
            if (sr != null) 
            {
                sr.color = new Color(1f, 0.5f, 0f); // Bright orange
                if (debugMode) Debug.Log("Changed Background0 to bright orange");
            }
        }
        else
        {
            if (debugMode) Debug.Log("Background0 not found!");
        }
    }
    
    void ModifyObjectColorsForStage2()
    {
        if (debugMode) Debug.Log("Modifying objects for Stage 2");
        
        // Modify floor color
        GameObject floor = GameObject.Find("Floor");
        if (floor != null)
        {
            SpriteRenderer sr = floor.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.color = new Color(1f, 0.8f, 0.2f); // Bright yellow sand
                if (debugMode) Debug.Log("Changed Floor to bright yellow sand");
            }
        }
        else
        {
            if (debugMode) Debug.Log("Floor not found!");
        }
        
        // Modify EnemyBuilding for desert theme
        GameObject enemyBuilding = GameObject.Find("EnemyBuilding");
        if (enemyBuilding != null)
        {
            SpriteRenderer[] srs = enemyBuilding.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in srs)
            {
                if (sr != null)
                {
                    sr.color = new Color(0.6f, 0.3f, 0.1f); // Dark brown sandstone
                }
            }
            if (debugMode) Debug.Log("Changed EnemyBuilding to dark brown");
        }
        else
        {
            if (debugMode) Debug.Log("EnemyBuilding not found!");
        }
        
        // Modify slingshot color
        GameObject slingshot = GameObject.Find("slingshot");
        if (slingshot != null)
        {
            SpriteRenderer[] srs = slingshot.GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer sr in srs)
            {
                sr.color = new Color(0.4f, 0.2f, 0.1f); // Very dark wood
            }
            if (debugMode) Debug.Log("Changed slingshot to very dark wood");
        }
        else
        {
            if (debugMode) Debug.Log("slingshot not found!");
        }
    }
    
    public static int GetCurrentStage()
    {
        StageManager sm = FindObjectOfType<StageManager>();
        return sm != null ? sm.currentStage : 1;
    }
}
