using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] GameObject instructionsPanel;

    [Header("Audio")]
    [SerializeField] AudioSource menuMusic;

    [Header("Main Menu Buttons")]
    [SerializeField] Button playButton;
    [SerializeField] Button instructionsButton;
    [SerializeField] Button quitButton;

    void Awake()
    {
        if (playButton)         playButton.onClick.AddListener(StartGame);
        if (instructionsButton) instructionsButton.onClick.AddListener(OpenInstructions);
        if (quitButton)         quitButton.onClick.AddListener(QuitGame);

        // Auto-find Back to Menu button inside Instructions panel
        if (instructionsPanel)
        {
            Button backBtn = instructionsPanel.GetComponentInChildren<Button>(true);
            if (backBtn != null)
                backBtn.onClick.AddListener(BackToMenu);
        }
    }

    void Start()
    {
        if (menuMusic && !menuMusic.isPlaying)
            menuMusic.Play();

        if (instructionsPanel)
            instructionsPanel.SetActive(false);
    }

    public void StartGame()        
    { 
        SceneManager.LoadScene("Game"); 
    }

    public void OpenInstructions() 
    { 
        if (instructionsPanel) instructionsPanel.SetActive(true); 
    }

    public void BackToMenu()       
    { 
        SceneManager.LoadScene("MainMenu"); 
    }

    public void QuitGame()         
    { 
        Debug.Log("Quit button pressed — exiting game.");
        Application.Quit(); 
    }
}
