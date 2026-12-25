using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Gestionnaire du menu principal : reprise de sauvegarde, nouvelle partie et navigation.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private Button continueButton;

    private void Start()
    {
        Debug.Log($"[Menu] HasSave = {SaveSystem.HasSave}");

        if (continueButton == null)
        {
            Debug.LogError("[Menu] Continue Button non assigné !");
            return;
        }

        // Verification de la validite de la sauvegarde
        if (SaveSystem.HasSave)
        {
            SaveData data = SaveSystem.Load();
            if (data == null)
            {
                Debug.LogWarning("[Menu] HasSave est vrai mais le JSON est illisible : suppression de la sauvegarde.");
                SaveSystem.Delete();
                continueButton.interactable = false;
            }
            else
            {
                continueButton.interactable = true;
            }
        }
        else
        {
            continueButton.interactable = false;
        }
    }

    /// <summary>
    /// Reprend la partie sauvegardee en rechargeant l'etat exact enregistre.
    /// </summary>
    public void OnContinueClicked()
    {
        Debug.Log("[Menu] Continue cliqué");
        AudioManager.Play(AudioManager.SoundId.Click);

        if (SaveSystem.HasSave)
        {
            SaveSystem.ContinueRequested = true;
            SaveData data = SaveSystem.Load();
            string sceneToLoad = (data != null && !string.IsNullOrEmpty(data.sceneName)) ? data.sceneName : gameSceneName;

            // Verification de la presence de la scene dans les Build Settings
            if (!Application.CanStreamedLevelBeLoaded(sceneToLoad))
            {
                Debug.LogWarning($"[Menu] La scène '{sceneToLoad}' n'est pas dans les Build Settings ! Repli sur '{gameSceneName}'.");
                sceneToLoad = gameSceneName;
            }

            SceneManager.LoadScene(sceneToLoad);
        }
    }

    /// <summary>
    /// Demarre une nouvelle partie : supprime l'ancienne sauvegarde puis charge la scene de jeu.
    /// </summary>
    public void OnStartClicked()
    {
        AudioManager.Play(AudioManager.SoundId.Click);
        SaveSystem.Delete();
        SaveSystem.ContinueRequested = false;
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>
    /// Ouvre le menu des options.
    /// </summary>
    public void OnOptionsClicked()
    {
        AudioManager.Play(AudioManager.SoundId.Click);
        Debug.Log("Options : a faire plus tard");
    }

    /// <summary>
    /// Quitte le jeu (arrete le mode Play dans l'editeur, quitte l'application en build).
    /// </summary>
    public void OnExitClicked()
    {
        AudioManager.Play(AudioManager.SoundId.Click);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
