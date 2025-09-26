using UnityEngine;
using System.Collections.Generic;
using Assets.Scripts;
using System.Linq;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public CameraFollow cameraFollow;
    int currentBirdIndex;
    public SlingShot slingshot;
    [HideInInspector]
    public static GameState CurrentGameState = GameState.Menu;
    private List<GameObject> Bricks;
    private List<GameObject> Birds;
    private List<GameObject> Pigs;

    [Header("Stage Progression")]
    public string[] stageScenes = { "stage1", "stage2", "stage3" };
    private int currentStageIndex = 0;

    // Use this for initialization
    void Start()
    {
        Debug.Log("GameManager Start - Initializing game");

        slingshot.enabled = false;
        //find all relevant game objects
        Bricks = new List<GameObject>(GameObject.FindGameObjectsWithTag("Brick"));
        Birds = new List<GameObject>(GameObject.FindGameObjectsWithTag("Bird"));
        Pigs = new List<GameObject>(GameObject.FindGameObjectsWithTag("Pig"));

        Debug.Log($"Found {Birds.Count} birds, {Pigs.Count} pigs, {Bricks.Count} bricks");

        //unsubscribe and resubscribe from the event
        //this ensures that we subscribe only once
        slingshot.BirdThrown -= Slingshot_BirdThrown; slingshot.BirdThrown += Slingshot_BirdThrown;

        // Detect current stage
        DetectCurrentStage();

        // Reset game state and bird index
        currentBirdIndex = 0;

        // Only set to Start if we're not in Menu state (let MenuManager handle the initial state)
        if (CurrentGameState != GameState.Menu)
        {
            CurrentGameState = GameState.Start;
        }

        Debug.Log($"Game initialized - State: {CurrentGameState}, Bird Index: {currentBirdIndex}");
    }

    void DetectCurrentStage()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        Debug.Log($"Detecting stage for scene: {currentSceneName}");
        Debug.Log($"Available stages: {string.Join(", ", stageScenes)}");

        for (int i = 0; i < stageScenes.Length; i++)
        {
            // Compare scene names directly (no path extraction needed)
            string sceneName = stageScenes[i];
            Debug.Log($"Comparing {currentSceneName} with {sceneName}");
            if (sceneName == currentSceneName)
            {
                currentStageIndex = i;
                Debug.Log($"Current stage: {i + 1} ({currentSceneName})");
                break;
            }
        }
    }


    // Update is called once per frame
    void Update()
    {
        switch (CurrentGameState)
        {
            case GameState.Menu:
                // Menu is handled by MenuManager
                break;
            case GameState.Start:
                //if player taps, begin animating the bird 
                //to the slingshot
                if (Input.GetMouseButtonUp(0))
                {
                    AnimateBirdToSlingshot();
                }
                break;
            case GameState.BirdMovingToSlingshot:
                //do nothing
                break;
            case GameState.Playing:
                if (slingshot.slingshotState == SlingshotState.BirdFlying)
                {
                    // Bird One
                    if (Input.GetMouseButtonDown(0)) // click anywhere on screen
                    {
                        var currentBirdGO = Birds[currentBirdIndex];
                        if (currentBirdGO != null && currentBirdGO.name == "redBird1")
                        {
                            var currentBird = currentBirdGO.GetComponent<Rigidbody2D>();
                            if (currentBird != null)
                            {
                                // make sure bird physics is active
                                currentBird.isKinematic = false;
                                currentBird.gravityScale = 1f;

                                // sudden slam downward
                                currentBird.AddForce(Vector2.down * 20f, ForceMode2D.Impulse);
                            }
                        }
                    }

                    // Bird Two: redBird2
                    if (Input.GetMouseButtonDown(0)) // click anywhere on screen
                    {
                        var currentBirdGO = Birds[currentBirdIndex];
                        if (currentBirdGO != null && currentBirdGO.name == "redBird2")
                        {
                            var rb = currentBirdGO.GetComponent<Rigidbody2D>();
                            if (rb != null)
                            {
                                // ensure bird is not kinematic
                                rb.isKinematic = false;
                                rb.gravityScale = 1f;

                                // make bird fly in the opposite direction
                                // multiply current velocity by -1 on x axis
                                Vector2 oppositeVelocity = new Vector2(-rb.velocity.x, rb.velocity.y);
                                rb.velocity = oppositeVelocity;

                                // optionally add a small force backward to emphasize effect
                                rb.AddForce(new Vector2(-5f, 0f), ForceMode2D.Impulse);
                            }
                        }
                    }

                    // Bird Two: redBird3
                    if (Input.GetMouseButtonDown(0)) // click anywhere on screen
                    {
                        var currentBirdGO = Birds[currentBirdIndex];
                        if (currentBirdGO != null && currentBirdGO.name == "redBird3")
                        {
                            var rb = currentBirdGO.GetComponent<Rigidbody2D>();
                            if (rb != null)
                            {
                                // increase the size to be bigger
                                rb.transform.localScale = new Vector3(5f, 5f, 5f);
                            }
                        }
                    }

                    // check if everything stopped or time exceeded
                    if (BricksBirdsPigsStoppedMoving() || Time.time - slingshot.TimeSinceThrown > 5f)
                    {
                        slingshot.enabled = false;
                        AnimateCameraToStartPosition();
                        CurrentGameState = GameState.BirdMovingToSlingshot;
                    }
                }
                break;
            //if we have won or lost, we will restart the level
            //in a normal game, we would show the "Won" screen 
            //and on tap the user would go to the next level
            case GameState.Won:
                if (Input.GetMouseButtonUp(0))
                {
                    // Go to next stage when won
                    GoToNextStage();
                }
                break;
            case GameState.Lost:
                if (Input.GetMouseButtonUp(0))
                {
                    // Restart current scene when lost
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
                break;
            default:
                break;
        }
    }



    private bool AllPigsDestroyed()
    {
        return Pigs.All(x => x == null);
    }


    void GoToNextStage()
    {
        Debug.Log($"Current stage index: {currentStageIndex}, Total stages: {stageScenes.Length}");
        Debug.Log($"Stage scenes: {string.Join(", ", stageScenes)}");

        currentStageIndex++;

        if (currentStageIndex < stageScenes.Length)
        {
            Debug.Log($"Going to Stage {currentStageIndex + 1}: {stageScenes[currentStageIndex]}");
            SceneManager.LoadScene(stageScenes[currentStageIndex]);
        }
        else
        {
            Debug.Log("All stages completed! Game finished!");
            // Restart from first stage
            currentStageIndex = 0;
            SceneManager.LoadScene(stageScenes[0]);
        }
    }


    private void AnimateCameraToStartPosition()
    {
        float duration = Vector2.Distance(Camera.main.transform.position, cameraFollow.StartingPosition) / 10f;
        if (duration == 0.0f) duration = 0.1f;
        //animate the camera to start
        Camera.main.transform.DOMove(cameraFollow.StartingPosition, duration). //end position
            OnComplete(() =>
                        {
                            cameraFollow.IsFollowing = false;
                            if (AllPigsDestroyed())
                            {
                                CurrentGameState = GameState.Won;
                            }
                            //animate the next bird, if available
                            else if (currentBirdIndex == Birds.Count - 1)
                            {
                                //no more birds, go to finished
                                CurrentGameState = GameState.Lost;
                            }
                            else
                            {
                                slingshot.slingshotState = SlingshotState.Idle;
                                //bird to throw is the next on the list
                                currentBirdIndex++;
                                AnimateBirdToSlingshot();
                            }
                        });
    }


    void AnimateBirdToSlingshot()
    {
        CurrentGameState = GameState.BirdMovingToSlingshot;
        Birds[currentBirdIndex].transform.DOMove
            (slingshot.BirdWaitPosition.transform.position, //final position
            Vector2.Distance(Birds[currentBirdIndex].transform.position / 10,
            slingshot.BirdWaitPosition.transform.position) / 10). //position
                OnComplete(() =>
                        {
                            CurrentGameState = GameState.Playing;
                            slingshot.enabled = true; //enable slingshot
                            //current bird is the current in the list
                            slingshot.BirdToThrow = Birds[currentBirdIndex];
                        });
    }


    private void Slingshot_BirdThrown(object sender, System.EventArgs e)
    {
        cameraFollow.BirdToFollow = Birds[currentBirdIndex].transform;
        cameraFollow.IsFollowing = true;
    }


    bool BricksBirdsPigsStoppedMoving()
    {
        foreach (var item in Bricks.Union(Birds).Union(Pigs))
        {
            if (item != null && item.GetComponent<Rigidbody2D>().velocity.sqrMagnitude > Constants.MinVelocity)
            {
                return false;
            }
        }

        return true;
    }


    public static void AutoResize(int screenWidth, int screenHeight)
    {
        Vector2 resizeRatio = new Vector2((float)Screen.width / screenWidth, (float)Screen.height / screenHeight);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(resizeRatio.x, resizeRatio.y, 1.0f));
    }


    void OnGUI()
    {
        AutoResize(800, 480);
        switch (CurrentGameState)
        {
            case GameState.Start:
                GUI.Label(new Rect(0, 150, 200, 100), "Tap the screen to start");
                break;
            case GameState.Won:
                GUI.Label(new Rect(0, 150, 200, 100), "You won! Tap the screen to continue");
                break;
            case GameState.Lost:
                GUI.Label(new Rect(0, 150, 200, 100), "You lost! Tap the screen to restart");
                break;
            default:
                break;
        }
    }


}
