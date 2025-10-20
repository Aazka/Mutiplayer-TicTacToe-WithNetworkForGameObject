using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GameVisualManager : NetworkBehaviour
{
    [SerializeField] private float gridSize = 3.5f;
    [SerializeField] private Transform crossPrefab;
    [SerializeField] private Transform circlePrefab;
    [SerializeField] private Transform lineCompletePrefab;
    private List<GameObject> visualGameObject;
    private void Start()
    {
        visualGameObject= new List<GameObject>();
        GameManager.instance.OnClickOnGridPosition += GameManager_OnClickOnGridPosition;
        GameManager.instance.OnGameWin += GameManager_OnGameWin;
        GameManager.instance.OnRematch += GameManager_OnRematch;
    }

    private void GameManager_OnRematch(object sender, System.EventArgs e)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        for (int i = 0;  i < visualGameObject.Count; i++)
            Destroy(visualGameObject[i]);
        visualGameObject.Clear();
    }

    private void GameManager_OnGameWin(object sender, GameManager.OnGamewinEventArgs e)
    {
        if (!NetworkManager.Singleton.IsServer) return; //Only server can spawn the line
        float eular = 0;
        switch(e.line.orientation)
        {
            case GameManager.Orientation.Horizontal: eular = 0; break;
            case GameManager.Orientation.Vertical: eular = 90; break;
            case GameManager.Orientation.DiagonalA: eular = 45; break;
            case GameManager.Orientation.DiagonalB: eular = -45; break;
        }
        var line=Instantiate(lineCompletePrefab,new Vector2(e.line.centerGridPosition.x,e.line.centerGridPosition.y),Quaternion.Euler(0,0, eular));
        line.GetComponent<NetworkObject>().Spawn(true);
        visualGameObject.Add(line.gameObject);
    }

    private void GameManager_OnClickOnGridPosition(object sender, GameManager.OnClickOnGridPositionEventArgs e)
    {
        SpawnObjectRpc(e.x,e.y, e.playerType);// Client call this function, instead to change this locally it call SpawnObject RPC message to server and server will run this SpawnObject function
    }
    [Rpc(SendTo.Server)]// This function will only work in NetworkBehaviour inheritance
    void SpawnObjectRpc(int x,int y,GameManager.PlayerType playerType)//One Rule for RPC is to add rpc in function name otherwise it though error
    {
         Transform prefabType;
        Debug.Log(playerType+" "+"PlayerType");
        /* this whole function will not work, Its a RPC which means 
         * it only take server side playerType which returns Cross
         * 
         switch (GameManager.instance.GetLocalPlayerType())
         {
             default:
             case GameManager.PlayerType.Cross:
                 prefabType = crossPrefab;
                 break;
             case GameManager.PlayerType.Circle:
                 prefabType = circlePrefab;
                 break;
         }*/
        switch (playerType)
        {
            default:
            case GameManager.PlayerType.Cross:
                prefabType = crossPrefab;
                break;
            case GameManager.PlayerType.Circle:
                prefabType = circlePrefab;
                break;
        }
        var spawned = Instantiate(prefabType, GetGridworldPosition(x, y),Quaternion.identity);
        spawned.GetComponent<NetworkObject>().Spawn(true);// This function can only run in server
        //spawned.position = GetGridworldPosition(x, y);//this line will not syncronise by default , to fix it we added networkTransform script to both the gameobjects
        visualGameObject.Add(spawned.gameObject);
    }
    private Vector2 GetGridworldPosition(int x,int y)
    {
        return new Vector2(-gridSize+x*gridSize, -gridSize + y * gridSize);
    }
}
