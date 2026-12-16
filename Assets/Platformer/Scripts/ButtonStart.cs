using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonStart : MonoBehaviour
{
    public void OnClick()
    {
        Debug.Log("Button clicked!");
        SceneManager.LoadScene("PlatformLevel01");
    }
}
