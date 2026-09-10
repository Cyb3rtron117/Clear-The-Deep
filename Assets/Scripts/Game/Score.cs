using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;


public class Score : MonoBehaviour
{
    public int _score; //the player's score
    public int _count; //the amount of scrap the player got
    public TMP_Text scoreText; //textbox to use for the scoreboard

    public static int totalScore; //variable of the players score that can be accessed in other scripts/scenes
    public static int totalCount; //variable of the players scrap count that can be accessed in other scripts/scenes
    public GameObject canvasObject;

    public GameObject timerSystem;
    [Header("Tutorial level only")]
    public leveltype _levelType;
    private bool tutorialTriggered = false;
    public GameObject tutorialTrigger;
    public Score()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string scoreText = _score.ToString(); //converts the player's score to text
        tutorialTriggered = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        switch (_levelType)
        {
            case leveltype.regular:
                scoreText.SetText("Points: " + _score + "\n" + "Barrel count:" + _count + "/20"); //sets the text in the textbox to the players score and scrap count
                totalScore = _score; //sets that public variable to the player's score
                totalCount = _count; //sets that public variable to the player's scrap count

                if (_count >= 20) //if the player collects 20 barrels, the game ends
                {
                    timerSystem.SetActive(false);
                    canvasObject.GetComponent<UIManager>().loadEnd();
                }
                break;

            case leveltype.tutorial:
                scoreText.SetText("Points: " + _score + "/26\n" + "Barrel count:" + _count + "/23");
                totalScore = _score;
                totalCount = _count;

                if (_count >= 23)
                {
                    canvasObject.GetComponent<UIManager>().loadTutorialEnd();
                }
                break;
        }
        
    }

    public void AddScore(int AddScore, int barrelAmount) //the function to add a certain amount of score to the scoreboard - determined by the scrap's value
    {
        _score += AddScore;
        _count += barrelAmount;
        if(_levelType == leveltype.tutorial && !tutorialTriggered)
        {
            tutorialTriggered = true;
            tutorialTrigger.GetComponent<Tutorial>().BarrelCollected();
        }
    }

    
}
public enum leveltype
{
    regular,
    tutorial
}