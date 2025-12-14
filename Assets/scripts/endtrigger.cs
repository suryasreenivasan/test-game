using UnityEngine;
using UnityEngine.SceneManagement;

public class endtrigger : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject completeLevelUI;
    private void OnTriggerEnter()
    {
        gameManager.CompleteLevel();
        completeLevelUI.SetActive(true);
    }
    

}
