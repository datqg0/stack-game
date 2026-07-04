using UnityEngine;
using System.Collections.Generic;
using TMPro;
public enum GameState
{
    Menu,
    Playing,
    Paused,
    GameOver
}
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    GameState currentGameState;
    public int score = 1;
    private int currentBlock;
    private int lastBlock;
    public GameObject movingBlockPrefab;
    List<GameObject> movingBlockPrefabs;
    public GameObject FollowCamera;
    public TextMeshProUGUI textScore;
    public GameObject ParticlePrefab;
    int movingX = 1;
    int n = 15000;
    float h=0.5f;
    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        currentGameState = GameState.Playing;
        initGame();
    }
    void initGame()
    {
        score = 0;
        movingBlockPrefabs = new List<GameObject>();
        currentBlock = 0;
        lastBlock = -1;
        for (int i = 0; i < n; i++) {
            GameObject temp = Instantiate(movingBlockPrefab,new Vector3(0,0,0),Quaternion.identity);
            movingBlockPrefabs.Add(temp);
            movingBlockPrefabs[i].SetActive(false);
        }   
        movingBlockPrefabs[0].transform.position= new Vector3 (0, h, 0);
        FollowCamera.transform.position= new Vector3 (FollowCamera.transform.position.x, h+5, FollowCamera.transform.position.z);
        movingBlockPrefabs[0].SetActive(true);
        currentBlock = 1;
        lastBlock = 0;
        h+=1;
        movingBlockPrefabs[lastBlock].GetComponent<MovingBlock>().speed = 0;
        textScore.text = score.ToString();
    }
    // Update is called once per frame
    void Update()
    {
        switch (currentGameState)
        {
            case GameState.Menu:
                Debug.Log("Menu");
                break;

            case GameState.Playing:
                Play();
                break;

            case GameState.Paused:
                Debug.Log("Paused");
                break;

            case GameState.GameOver:
                GameOver();
                break;
        }
    }
    void Pause()
    {
        
    }
    void Exit()
    {
        
    }
    void ToPlay ()
    {
        currentGameState=GameState.Playing;
    }
    void GameOver()
    {
        currentGameState=GameState.GameOver;
        movingBlockPrefabs[currentBlock].SetActive(false);
    }
    void LeaderBoard()
    {
        
    }
    void ChangeSkin()
    {
        
    }
    void Play()
    {
       if(Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.Space)){
            float deltaX = movingBlockPrefabs[currentBlock].transform.position.x - movingBlockPrefabs[lastBlock].transform.position.x;
            float deltaZ = movingBlockPrefabs[currentBlock].transform.position.z - movingBlockPrefabs[lastBlock].transform.position.z;
            float overlapX = movingBlockPrefabs[lastBlock].transform.localScale.x-Mathf.Abs(deltaX);
            float overlapZ = movingBlockPrefabs[lastBlock].transform.localScale.z-Mathf.Abs(deltaZ);
            if(overlapX<0||overlapZ<0)
            {
                Debug.Log("GameOver");
                GameOver();
            }
            Vector3 scale = movingBlockPrefabs[currentBlock].transform.localScale;
            scale.x = overlapX;
            scale.z = overlapZ;
            movingBlockPrefabs[currentBlock].transform.localScale = scale;
            float newX = movingBlockPrefabs[lastBlock].transform.position.x + deltaX/2f;
            float newZ = movingBlockPrefabs[lastBlock].transform.position.z + deltaZ/2f;
            movingBlockPrefabs[currentBlock].transform.position = new Vector3 (newX,movingBlockPrefabs[currentBlock].transform.position.y,newZ);
            if(deltaX!=0)
            {
                float cutSize = Mathf.Abs(deltaX);
                GameObject cutPiece = Instantiate(movingBlockPrefab);
                cutPiece.transform.localScale = new Vector3(
                    cutSize,
                    movingBlockPrefabs[currentBlock].transform.localScale.y,
                    movingBlockPrefabs[currentBlock].transform.localScale.z
                );
                overlapX*= deltaX/Mathf.Abs(deltaX);
                float cutX = movingBlockPrefabs[currentBlock].transform.position.x + overlapX / 2f;
                cutPiece.transform.position = new Vector3(
                    cutX,
                    movingBlockPrefabs[currentBlock].transform.position.y,
                    movingBlockPrefabs[currentBlock].transform.position.z
                );
                cutPiece.AddComponent<Rigidbody>();
                Destroy(cutPiece, 3f);
            }
            if(deltaZ!=0)
            {   
                float cutSize = Mathf.Abs(deltaZ);
                GameObject cutPiece = Instantiate(movingBlockPrefab);
                cutPiece.transform.localScale = new Vector3(
                    movingBlockPrefabs[currentBlock].transform.localScale.x,
                    movingBlockPrefabs[currentBlock].transform.localScale.y,
                    cutSize
                );
                overlapZ*= deltaZ/Mathf.Abs(deltaZ);
                float cutZ = movingBlockPrefabs[currentBlock].transform.position.z + overlapZ / 2f;
                cutPiece.transform.position = new Vector3(
                    movingBlockPrefabs[currentBlock].transform.position.x,
                    movingBlockPrefabs[currentBlock].transform.position.y,
                    cutZ
                );
                cutPiece.AddComponent<Rigidbody>();
                Destroy(cutPiece, 3f);
            }
            //creat new block
            lastBlock = currentBlock;
            currentBlock = (currentBlock + 1) % n;
            if(movingX==1) {
                movingBlockPrefabs[currentBlock].transform.position= new Vector3 (Random.Range(7,11), h, 0);
            }
            else {
                movingBlockPrefabs[currentBlock].transform.position= new Vector3 (0, h, Random.Range(7,11));
            }
            movingBlockPrefabs[currentBlock].GetComponent<MovingBlock>().movingX = movingX;
            movingBlockPrefabs[currentBlock].SetActive(true);
            movingBlockPrefabs[currentBlock].GetComponent<MovingBlock>().speed = Mathf.Min(Random.Range(8,10)+score/10,25f);
            movingBlockPrefabs[currentBlock].transform.localScale =  movingBlockPrefabs[lastBlock].transform.localScale;
            movingBlockPrefabs[currentBlock].transform.position =  new Vector3(movingBlockPrefabs[lastBlock].transform.position.x,movingBlockPrefabs[currentBlock].transform.position.y,movingBlockPrefabs[lastBlock].transform.position.z);

            h+=1;
            movingBlockPrefabs[lastBlock].GetComponent<MovingBlock>().speed = 0;
            movingX = 1-movingX;
            score++;
            textScore.text = score.ToString();
       }
       FollowCamera.transform.position = Vector3.Lerp(FollowCamera.transform.position, new Vector3(FollowCamera.transform.position.x, h + 5, FollowCamera.transform.position.z), Time.deltaTime * 5f);
    }
}
