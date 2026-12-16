using UnityEngine;
using UnityEngine.UIElements;

public class EndGameUI : MonoBehaviour
{
    [SerializeField] public GameState gameState;

    private Label _resultText;
    private Label _scoreText;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        _resultText = root.Q<Label>("ResultText");
        _scoreText = root.Q<Label>("ScoreText");

        if (gameState.gameFinished)
        {
            _resultText.text = gameState.playerWon ? "You Win!" : "You Lost!";
            _scoreText.text = "Final Score: " + gameState.score;
        }
        else
        {
            _resultText.text = "";
            _scoreText.text = "";
        }
    }
}