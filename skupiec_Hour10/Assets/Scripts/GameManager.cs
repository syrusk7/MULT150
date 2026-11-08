using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GoalScript red, green, blue, orange, chaos;
    private bool isGameOver = false;
	public GameObject player;

	// Flags that control the state of the game
	private float elapsedTime = 0;
    private FirstPersonController fpsController;

    void Start ()
	{
		// Finds the First Person Controller script on the Player
		fpsController = player.GetComponent<FirstPersonController> ();
	}
    void Update()
    {
        isGameOver = red.isSolved && green.isSolved && blue.isSolved && orange.isSolved && chaos.isSolved;
        // Add time to the clock if the game is running
		if (!isGameOver)
		{
			elapsedTime = elapsedTime + Time.deltaTime;
		} else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            fpsController.enabled = false;
        }
    }
    void OnGUI()
    {	
		if(!isGameOver)
		{ 
			// If the game is running, show the current time
			GUI.Box(new Rect(Screen.width / 2 - 65, Screen.height - 115, 130, 40), "Your Time Is");
			GUI.Label(new Rect(Screen.width / 2 - 10, Screen.height - 100, 20, 30), ((int)elapsedTime).ToString());
		}
        if(isGameOver)
        {
            Rect rect = new Rect (Screen.width / 2 - 100, Screen.height / 2 - 75, 200, 75);
            GUI.Box (rect, "Game Over");
            Rect rect2 = new Rect (Screen.width / 2 - 30, Screen.height / 2 - 50, 60, 50);
            GUI.Label (rect2, "Good Job!");

            GUI.Box(new Rect(Screen.width / 2 - 65, 85, 130, 40), "Your Time Was");
			GUI.Label(new Rect(Screen.width / 2 - 10, 100, 20, 30), ((int)elapsedTime).ToString());
            
            string message = "Click or Press Enter to Play Again";
			//Define a new rectangle for the UI on the screen
			Rect startButton = new Rect(Screen.width/2 - 120, Screen.height/2, 240, 30);

			if (GUI.Button(startButton, message) || Input.GetKeyDown(KeyCode.Return))
			{
				//start the game if the user clicks to play
				RestartGame ();
			}
        }
    }

    private void RestartGame()
	{
        if (isGameOver)
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);            
        }
	}

}
