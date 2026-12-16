using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    [SerializeField] public GameState gameState;

    [SerializeField] private string sceneToLoadWin;
    [SerializeField] private string sceneToLoadLose;

    private Label _scoreText;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        _scoreText = root.Q<Label>("ScoreText");

        if (_scoreText != null)
        {
            UpdateScore();
        }
    }

    public void LoadScene()
    {
        if (gameState.playerWon)
        {
            SceneManager.LoadScene(sceneToLoadWin);
        }
        else
        {
            SceneManager.LoadScene(sceneToLoadLose);
        }
    }

    public void IncrementScore()
    {
        gameState.score += 10;
        UpdateScore();
    }

    public void UpdateScore()
    {
        if (_scoreText != null)
        {
            _scoreText.text = "Score: " + gameState.score;
        }
    }

}
