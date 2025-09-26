using UnityEngine;
using UnityEngine.SceneManagement;
using Assets.Scripts;

public class MenuManager : MonoBehaviour
{
    public bool showMenu = true;
    
    void Start()
    {
        // Check if we're in stage2 or stage3 - if so, don't show menu
        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        if (currentScene == "stage2" || currentScene == "stage3")
        {
            showMenu = false;
            Time.timeScale = 1f;
            GameManager.CurrentGameState = GameState.Start;
            return;
        }
        
        // Show menu by default in stage1
        if (showMenu)
        {
            // Set game state to Menu if it's not already set
            if (GameManager.CurrentGameState != GameState.Menu)
            {
                GameManager.CurrentGameState = GameState.Menu;
            }
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }
    
    void OnGUI()
    {
        if (showMenu)
        {
            // Auto-resize for different screen sizes
            GameManager.AutoResize(800, 480);
            
            // Menu background (semi-transparent black)
            GUI.Box(new Rect(0, 0, Screen.width, Screen.height), "");
            
            if (GameManager.CurrentGameState == Assets.Scripts.GameState.Menu)
            {
                // Main Menu
                GUI.Label(new Rect(300, 100, 200, 50), "ANY BIRDS");
                
                // Play button
                if (GUI.Button(new Rect(300, 180, 200, 50), "PLAY"))
                {
                    ShowStageSelection();
                }
                
                // Exit button
                if (GUI.Button(new Rect(300, 250, 200, 50), "EXIT"))
                {
                    ExitGame();
                }
            }
            else if (GameManager.CurrentGameState == Assets.Scripts.GameState.StageSelection)
            {
                // Difficulty Selection Menu
                GUI.Label(new Rect(300, 100, 200, 50), "SELECT DIFFICULTY");

                if (GUI.Button(new Rect(250, 180, 150, 50), "EASY"))
                {
                    Assets.Scripts.DifficultySettings.SetDifficulty(Assets.Scripts.GameDifficulty.Easy);
                    ApplyDifficultyToExistingPigs();
                    StartStage(1);
                }

                if (GUI.Button(new Rect(420, 180, 150, 50), "HARD"))
                {
                    Assets.Scripts.DifficultySettings.SetDifficulty(Assets.Scripts.GameDifficulty.Hard);
                    ApplyDifficultyToExistingPigs();
                    StartStage(1);
                }
                
                // Back button
                if (GUI.Button(new Rect(300, 280, 200, 50), "BACK"))
                {
                    BackToMainMenu();
                }
            }
        }
    }
    
    public void ShowStageSelection()
    {
        GameManager.CurrentGameState = Assets.Scripts.GameState.StageSelection;
    }
    
    public void StartStage(int stageNumber)
    {
        showMenu = false;
        Time.timeScale = 1f; // Resume game time
        
        // Set the current stage and start the game
        SetCurrentStage(stageNumber);
        GameManager.CurrentGameState = Assets.Scripts.GameState.Start;
    }

    void ApplyDifficultyToExistingPigs()
    {
        var pigs = GameObject.FindGameObjectsWithTag("Pig");
        foreach (var pig in pigs)
        {
            var comp = pig.GetComponent<Pig>();
            if (comp != null)
                comp.ApplyDifficulty();
        }
    }
    
    void SetCurrentStage(int stageNumber)
    {
        // Find or create StageManager
        StageManager stageManager = FindObjectOfType<StageManager>();
        if (stageManager == null)
        {
            GameObject stageManagerObj = new GameObject("StageManager");
            stageManager = stageManagerObj.AddComponent<StageManager>();
        }
        
        // Set the stage and apply theme
        stageManager.currentStage = stageNumber;
        stageManager.SetupStage();
    }
    
    public void BackToMainMenu()
    {
        GameManager.CurrentGameState = Assets.Scripts.GameState.Menu;
    }
    
    public void ExitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
