
using UnityEngine;

public class PlayerCharacterDisplay : MonoBehaviour
{
    public GameObject[] characters;

    void Start()
    {
        int selected = CharacterSelectManager.SelectedCharacter;

        for (int i = 0; i < characters.Length; i++)
        {
            if (characters[i] != null)
            {
                characters[i].SetActive(i == selected);
            }
        }
    }
}
