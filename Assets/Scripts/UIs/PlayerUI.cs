using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private GameObject crossArrowGameObject;
    [SerializeField] private GameObject circleArrowGameObject;
    [SerializeField] private GameObject crossArrowTextGameObject;
    [SerializeField] private GameObject circleArrowTextGameObject;

    private void Awake()
    {
        crossArrowGameObject.SetActive(false);
        circleArrowGameObject.SetActive(false);
        crossArrowTextGameObject.SetActive(false);
        circleArrowTextGameObject.SetActive(false);
    }
    private void Start()
    {
        GameManager.instance.OnGameStarts += GameManager_OnGameStarts;
        GameManager.instance.OnCurrentPlayablePlayerTypeChaneg += GameManager_OnCurrentPlayablePlayerTypeChaneg; ;
    }

    private void GameManager_OnCurrentPlayablePlayerTypeChaneg(object sender, System.EventArgs e)
    {
        UpdateCurrentArrow();
    }

    private void GameManager_OnGameStarts(object sender, System.EventArgs e)
    {
        if (GameManager.instance.GetLocalPlayerType() == GameManager.PlayerType.Cross)
            crossArrowTextGameObject.SetActive(true);
        else
            circleArrowTextGameObject.SetActive(true);
        UpdateCurrentArrow();
    }
    void UpdateCurrentArrow()
    {
        if (GameManager.instance.GetCurrentPlayablePlayerType() == GameManager.PlayerType.Cross)
        {
            crossArrowGameObject.SetActive(true);
            circleArrowGameObject.SetActive(false);
        }
        else
        {
            crossArrowGameObject.SetActive(false);
            circleArrowGameObject.SetActive(true);
        }
    }
}
