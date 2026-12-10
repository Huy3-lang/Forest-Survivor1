
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public void OpenCharacterSelect()
    {
        SceneManager.LoadScene("CharacterSelect");
    }
}
