using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public enum PlayerType
    {
        None,
        Cross,
        Circle
    }
    public enum Orientation
    {
        Horizontal,
        Vertical,
        DiagonalA,
        DiagonalB
    }
    public struct Line//:INetworkSerializable
    {
        public List<Vector2Int> gridVector2IntList;
        public Vector2Int centerGridPosition;
        public Orientation orientation;

       /* public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref centerGridPosition);
            serializer.SerializeValue(ref orientation);
            serializer.SerializeValue(ref gridVector2IntList);
        }*/
    }
    private PlayerType playerType;
    private PlayerType[,] playerTypesArray; 
    private NetworkVariable<PlayerType> currentPlayablePlayerType=new NetworkVariable<PlayerType>();
    public static GameManager instance { get; private set; }
    public event EventHandler OnGameStarts;
    public event EventHandler OnRematch;
    public event EventHandler OnGameTie;
    public event EventHandler<OnGamewinEventArgs> OnGameWin;
    public class OnGamewinEventArgs:EventArgs
    {
        public Line line;
        public PlayerType winPlayerType;
    }
    public event EventHandler OnCurrentPlayablePlayerTypeChaneg;
    public event EventHandler<OnClickOnGridPositionEventArgs> OnClickOnGridPosition;
    public class OnClickOnGridPositionEventArgs : EventArgs
    {
        public int x;
        public int y;
        public PlayerType playerType;
    }
    private List<Line> lineList;

    private void Awake()
    {
        instance = this;
        playerTypesArray=new PlayerType[3,3];
        lineList = new List<Line>
        {
            //Horizontal lines
            new Line
            {
                gridVector2IntList=new List<Vector2Int> {new Vector2Int(0,0),new Vector2Int(1,0),new Vector2Int(2,0) },
                centerGridPosition=new Vector2Int(1,0),
                orientation=Orientation.Horizontal
            },
            new Line
            {
                gridVector2IntList=new List<Vector2Int> {new Vector2Int(0,1),new Vector2Int(1,1),new Vector2Int(2,1) },
                centerGridPosition=new Vector2Int(1,1),
                orientation=Orientation.Horizontal
            },
            new Line
            {
                gridVector2IntList=new List<Vector2Int> {new Vector2Int(0,2),new Vector2Int(1,2),new Vector2Int(2,2) },
                centerGridPosition=new Vector2Int(1,2),
                orientation=Orientation.Horizontal
            },

            //Vertical Line
            new Line
            {
                gridVector2IntList=new List<Vector2Int> {new Vector2Int(0,0),new Vector2Int(0,1),new Vector2Int(0,2) },
                centerGridPosition=new Vector2Int(0,1),
                orientation=Orientation.Vertical
            },
            new Line
            {
                gridVector2IntList=new List<Vector2Int> {new Vector2Int(1,0),new Vector2Int(1,1),new Vector2Int(1,2) },
                centerGridPosition=new Vector2Int(1,1),
                orientation=Orientation.Vertical
            },
            new Line
            {
                gridVector2IntList=new List<Vector2Int> {new Vector2Int(2,0),new Vector2Int(2, 1),new Vector2Int(2,2) },
                centerGridPosition=new Vector2Int(2,1),
                orientation=Orientation.Vertical
            },
            //Diagonal
            new Line
            {
                gridVector2IntList=new List<Vector2Int> {new Vector2Int(0,0),new Vector2Int(1,1),new Vector2Int(2,2) },
                centerGridPosition=new Vector2Int(1,1),
                orientation=Orientation.DiagonalA
            },
            new Line
            {
                gridVector2IntList=new List<Vector2Int> {new Vector2Int(0,2),new Vector2Int(1,1),new Vector2Int(2,0) },
                centerGridPosition=new Vector2Int(1,1),
                orientation=Orientation.DiagonalB
            }
        };
    }
    public override void OnNetworkSpawn()// This function runs when connection is set
    {
        Debug.Log("NetworkID" + " " + NetworkManager.Singleton.LocalClientId);// it returns client ID
        if (NetworkManager.Singleton.LocalClientId==0)
            playerType=PlayerType.Cross;
        else
            playerType=PlayerType.Circle;
        if(IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += NetworkManager_OnClientConnectedCallback;
        }
        currentPlayablePlayerType.OnValueChanged += (PlayerType olderPlayerType, PlayerType newPlayertype) =>
        {
            OnCurrentPlayablePlayerTypeChaneg?.Invoke(this, EventArgs.Empty);
        };//Whenever the value changes it fire this event
    }

    private void NetworkManager_OnClientConnectedCallback(ulong obj)
    {
        if(NetworkManager.Singleton.ConnectedClientsList.Count==2)
        {
            currentPlayablePlayerType.Value = PlayerType.Cross;
            TriggerOnGameStartRpc();
        }
    }
    [Rpc(SendTo.ClientsAndHost)]// To Tell both client and server
    private void TriggerOnGameStartRpc()
    {
        OnGameStarts?.Invoke(null, EventArgs.Empty);//StartsGame
    }

    [Rpc(SendTo.Server)]
    public void ClickedOnGridPositionRpc(int x, int y,PlayerType playerType)
    {
        Debug.Log("Clicking" + " " + x + " " + y+" "+ playerType);
        if (playerType != currentPlayablePlayerType.Value) return;// as we want currentPlayablePlayerType only manage by server side
        if (playerTypesArray[x, y] != PlayerType.None) return;// Already Occupied
        playerTypesArray[x, y]=playerType;
        OnClickOnGridPosition?.Invoke(this, new OnClickOnGridPositionEventArgs {
            x = x,
            y=y,
            playerType = playerType
        });
        switch (currentPlayablePlayerType.Value)
        {
            default:
                case PlayerType.Cross:
                currentPlayablePlayerType.Value = PlayerType.Circle;
                break;
                case PlayerType.Circle:
                currentPlayablePlayerType.Value = PlayerType.Cross;
                break;
        }
        TestWinner();
       // TriggerOnCurrentPlayablePlayerTypeChanegRpc();
    }
/*    [Rpc(SendTo.ClientsAndHost)]// To Tell both client and server
    private void TriggerOnCurrentPlayablePlayerTypeChanegRpc()
    {
        OnCurrentPlayablePlayerTypeChaneg?.Invoke(this, EventArgs.Empty);
    }*/

    public PlayerType GetLocalPlayerType()
    {
        return playerType;
    }
    public PlayerType GetCurrentPlayablePlayerType()
    {
        return currentPlayablePlayerType.Value;
    }
    private bool TestWinnerLine(Line line)
    {
        return TestWinnerLine(
            playerTypesArray[line.gridVector2IntList[0].x, line.gridVector2IntList[0].y],
            playerTypesArray[line.gridVector2IntList[1].x, line.gridVector2IntList[1].y],
            playerTypesArray[line.gridVector2IntList[2].x, line.gridVector2IntList[2].y]
            );
    }
    private bool TestWinnerLine(PlayerType aplayerType,PlayerType bPlayerType,PlayerType cPlayerType)
    {
        return
            aplayerType != PlayerType.None &&
            aplayerType == bPlayerType &&
            bPlayerType == cPlayerType;
    }
    private void TestWinner()
    {
        for (int i = 0;i<lineList.Count;i++) 
        {
            Line line=lineList[i];
            if (TestWinnerLine(line))
            {
                currentPlayablePlayerType.Value = PlayerType.None;
                TriggerOnGameWinRpc(i, playerTypesArray[line.centerGridPosition.x, line.centerGridPosition.y]);
                return;
            }
        }
        bool hasTie = true;
        for (int i = 0; i < playerTypesArray.GetLength(0); i++)
        {
            for (int j = 0; j < playerTypesArray.GetLength(1); j++)
            {
                if (playerTypesArray[i, j] == PlayerType.None)
                {
                    hasTie = false;
                    break;
                }
            }
        }
        if (hasTie)
        {
            TriggerOnGameTieRpc();
        }
    }
    [Rpc(SendTo.ClientsAndHost)]// To Tell both client and server
    private void TriggerOnGameWinRpc(int lineIndex,PlayerType winplayerType)//U can not pass Line line as a parameter cuz of RPC limitation (only value type)
    {                                             // passing simple index or offset will help u to save bandwith
        Line line = lineList[lineIndex];
        OnGameWin?.Invoke(this, new OnGamewinEventArgs
        {
            line = line,
            winPlayerType =winplayerType,
        });
    }
    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameTieRpc()
    {
        OnGameTie?.Invoke(this, EventArgs.Empty);

    }
    [Rpc(SendTo.Server)]
    public void RematchRpc()
    {
        for(int i = 0;i<playerTypesArray.GetLength(0);i++)
            for (int j = 0; j < playerTypesArray.GetLength(1); j++)
                playerTypesArray[i,j]=PlayerType.None;
        currentPlayablePlayerType.Value = PlayerType.Cross;
        TriggerOnGameRemetchRpc();
    }
    [Rpc(SendTo.ClientsAndHost)]
    private void TriggerOnGameRemetchRpc()
    {
        OnRematch?.Invoke(this, EventArgs.Empty);
    }
}
/*
 * In this game Server will the only one who has right to spawn data. Client can't spawn, thats intentionally
 * To make client spawn or take its move (give input) we use RPC
 * In this game the spawning object will only be done by server side not in client side,
 * essentionally we need Client to tell a message to the server to run some function as opposed to the 
 * client that function will run locally that procedure is called RPC's (Remote Procedure Calls)
 * Its send a message from a client to a server or vice versa and that message is just really tell a code to run a
 * specific function
 * 
 * 
 * 
 * After adding NetworkTranform script to both object, we uncheck that paremeter which are not useful cuz of bandwith.
 * BandWidth is imp in multiplayer, u should synchronise as little data as u need to, one reason it, the price u
 * provide the cloud is depend on how much bandwidth u use, so the less u synchronise the better
 * 
 * Keep in mind RPC will not take any reference type parameter (Class, gameobject) only take value type
 * struct, NetworkObjectReference
 * 
 * Network variable are the variable which are synchronise accros the network. Network Variable need to be 
 * initilized exactly when they are created
 */