using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class SwitchToScene02 : MonoBehaviour
{
    private Button _changeToScene02Button;

    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        _changeToScene02Button = root.Q<Button>("ChangeToScene02");

        if(_changeToScene02Button != null)
        {
            _changeToScene02Button.clicked += ChangeToScene02;            
        }

    }

    private void OnDisable()
    {
        if(_changeToScene02Button != null)
        {
            _changeToScene02Button.clicked -= ChangeToScene02;
        }
    }

    private void ChangeToScene02()
    {
        SceneManager.LoadScene("Level01");
    }
}
