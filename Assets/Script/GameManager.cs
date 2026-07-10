using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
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
    //button
    public GameObject PauseButton;
    public GameObject PlayButton;
    public GameObject TryAgainButton;
    public TMP_Text  Score;
    public TMP_Text HighScore;
    public GameObject ArchivementButton;
    public GameObject InformationButton;
    public GameObject SettingButton;
    public GameObject RankingButton;
    public GameObject ImageScore;
    public GameObject ImageHiScore;
    public GameObject ExitButton;
    public GameObject ResumeButton;
    int HighScoreSave ;


    int movingX = 1;
    int n = 5000;
    float h=0.5f;
    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        HighScoreSave = PlayerPrefs.GetInt("HighScore");
        currentGameState = GameState.Menu;
        movingBlockPrefabs = new List<GameObject>();
    }
    void initGame()
    {
        currentGameState = GameState.Playing;
        textScore.gameObject.SetActive(true);
        score = 0;
        currentBlock = 0;
        lastBlock = -1;
        if(movingBlockPrefabs.Count<n) {
            for (int i = 0; i < 2*n; i++) {
                GameObject temp = Instantiate(movingBlockPrefab,new Vector3(0,0,0),Quaternion.identity);
                movingBlockPrefabs.Add(temp);
                movingBlockPrefabs[i].SetActive(false);
            }   
        }
        for (int i = 0; i < movingBlockPrefabs.Count; i++) {
            movingBlockPrefabs[i].transform.position = new Vector3 (0,0,0);
            movingBlockPrefabs[i].transform.localScale = new Vector3 (5,1,5);
            movingBlockPrefabs[i].SetActive(false);
        }   
        h=0.5f;
        movingBlockPrefabs[0].transform.position= new Vector3 (0, h, 0);
        FollowCamera.transform.position= new Vector3 (FollowCamera.transform.position.x, h+5, FollowCamera.transform.position.z);
        movingBlockPrefabs[0].SetActive(true);
        currentBlock = 1;
        lastBlock = 0;
        h=1.5f;
        movingBlockPrefabs[lastBlock].GetComponent<MovingBlock>().speed = 0;
        textScore.text = score.ToString();
    }
    // Update is called once per frame
    void Update()
    {
        switch (currentGameState)
        {
            case GameState.Menu:
                break;

            case GameState.Playing:
                Play();
                break;

            case GameState.Paused:
                break;

            case GameState.GameOver:
                break;
        }
    }
    public void Pause()
    {
        textScore.gameObject.SetActive(false);
        ExitButton.SetActive(true);
        ResumeButton.SetActive(true);
        PauseButton.SetActive(false);
        currentGameState=GameState.Paused;
        Time.timeScale = 0f;
    }
    public void Resume()
    {
        textScore.gameObject.SetActive(true);
        ResumeButton.SetActive(false);
        PauseButton.SetActive(true);
        ExitButton.SetActive(false);
        currentGameState=GameState.Playing;
        Time.timeScale = 1f;
    }
    
    public void Exit()
    {
        Time.timeScale = 1f;
        textScore.gameObject.SetActive(false);
        ResumeButton.SetActive(false);
        ImageHiScore.SetActive(false);
        ImageScore.SetActive(false);
        ExitButton.SetActive(false);
        TryAgainButton.SetActive(false);
        ArchivementButton.SetActive(true);
        InformationButton.SetActive(true);
        SettingButton.SetActive(true);
        RankingButton.SetActive(true);
        PlayButton.SetActive(true);
        PauseButton.SetActive(false);
        currentGameState =  GameState.Menu;
    }
    public void ToPlay ()
    {
        ImageHiScore.SetActive(false);
        ImageScore.SetActive(false);
        ExitButton.SetActive(false);
        TryAgainButton.SetActive(false);
        ArchivementButton.SetActive(false);
        InformationButton.SetActive(false);
        SettingButton.SetActive(false);
        RankingButton.SetActive(false);
        PlayButton.SetActive(false);
        PauseButton.SetActive(true);
        initGame();
    }
    public void GameOver()
    {
        textScore.gameObject.SetActive(false);
        PlayButton.SetActive(false);
        PauseButton.SetActive(false);
        TryAgainButton.SetActive(true);
        ExitButton.SetActive(true);
        ImageScore.SetActive(true);
        ImageHiScore.SetActive(true);
        Score.text = "Score\n" + score.ToString();
        if(score>HighScoreSave)
        {
            //Savescoretocloud
            HighScoreSave = score;
        }
        HighScore.text ="Highscore\n" +  HighScoreSave.ToString();
        currentGameState=GameState.GameOver;
        movingBlockPrefabs[currentBlock].SetActive(false);
    }
    public void LeaderBoard_Button_Click()
    {
        SceneManager.LoadScene("rank");
    }
    public void Achivement_Button_Click()
    {
        SceneManager.LoadScene("Achivement");
    }
    public void Setting_Button_Click()
    {
        SceneManager.LoadScene("Setting");
    }
    public void Information_Button_Click()
    {
        SceneManager.LoadScene("info");
    }
    public void ChangeSkin()
    {
        
    }

    void Play()
    {
       if(Input.GetKeyDown(KeyCode.Space)){
            float deltaX = movingBlockPrefabs[currentBlock].transform.position.x - movingBlockPrefabs[lastBlock].transform.position.x;
            float deltaZ = movingBlockPrefabs[currentBlock].transform.position.z - movingBlockPrefabs[lastBlock].transform.position.z;
            float overlapX = movingBlockPrefabs[lastBlock].transform.localScale.x-Mathf.Abs(deltaX);
            float overlapZ = movingBlockPrefabs[lastBlock].transform.localScale.z-Mathf.Abs(deltaZ);
            if(overlapX<0||overlapZ<0)
            {
                Debug.Log("GameOver");
                currentGameState = GameState.GameOver;
                GameOver();
                return;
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
                Collider rb = cutPiece.GetComponent<Collider>();
                rb.isTrigger = false;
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
                Collider rb = cutPiece.GetComponent<Collider>();
                rb.isTrigger = false;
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
