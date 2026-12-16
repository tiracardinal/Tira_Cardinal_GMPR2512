using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayToLevel01 : MonoBehaviour
{
    private Button _startButton;

    [SerializeField] GameState gameState;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        _startButton = root.Q<Button>("StartButton");

        if (_startButton != null)
        {
            _startButton.clicked += StartToLevel01;
        }
    }

    private void OnDisable()
    {
        if (_startButton != null)
        {
            _startButton.clicked -= StartToLevel01;
        }
    }

    private void StartToLevel01()
    {
        gameState.score = 0;
        gameState.playerWon = false;
        gameState.gameFinished = false;
        SceneManager.LoadScene("Level01");
    }
}
