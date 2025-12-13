using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField]
    private TMP_InputField playerNameInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerDataManager.Instance.LoadPlayerData();
        UpdatePlaceHolderText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdatePlaceHolderText()
    {
        if (playerNameInput != null)
        {
            if (PlayerDataManager.Instance.playerName != null)
            {
                TextMeshProUGUI placeHolderText = playerNameInput.placeholder.GetComponent<TextMeshProUGUI>();
                playerNameInput.text = PlayerDataManager.Instance.playerName;
                placeHolderText.text = PlayerDataManager.Instance.playerName;
            }
        }

    }

    public void StartGameClick()
    {
        if (playerNameInput != null)
        {
            if (playerNameInput.text != PlayerDataManager.Instance.playerName)
            {
                PlayerDataManager.Instance.playerName = playerNameInput.text;
            }
            else
            {
                SceneManager.LoadScene("main");
                return;
            }
        }

        PlayerDataManager.Instance.SavePlayerData();
        SceneManager.LoadScene("main");
    }
}
