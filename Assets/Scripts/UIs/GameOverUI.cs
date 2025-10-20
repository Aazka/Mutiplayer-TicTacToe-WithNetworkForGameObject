using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultTextMesh;
    [SerializeField] private Color winColor;
    [SerializeField] private Color loseColor;
    [SerializeField] private Color tieColor;
    [SerializeField] private Button rematch;

    private void Start()
    {
        GameManager.instance.OnGameWin += GameManager_OnGameWin;
        rematch.onClick.AddListener(() => GameManager.instance.RematchRpc());
        GameManager.instance.OnRematch += GameManager_OnRematch;
        GameManager.instance.OnGameTie += GameManager_OnGameTie ;
        EnableDisableObject(false);
    }

    private void GameManager_OnGameTie(object sender, System.EventArgs e)
    {
        resultTextMesh.text = "Tie";
        resultTextMesh.color = tieColor;
        EnableDisableObject(true);
    }

    private void GameManager_OnRematch(object sender, System.EventArgs e)
    {
        EnableDisableObject(false);
    }

    private void GameManager_OnGameWin(object sender, GameManager.OnGamewinEventArgs e)
    {
        if(e.winPlayerType==GameManager.instance.GetLocalPlayerType())
        {
            resultTextMesh.text = "You Win";
            resultTextMesh.color=winColor;
        }
        else
        {
            resultTextMesh.text = "You Lose";
            resultTextMesh.color = loseColor;
        }
        EnableDisableObject(true);
    }

    private void EnableDisableObject(bool val)=>this.gameObject.SetActive(val);
}
