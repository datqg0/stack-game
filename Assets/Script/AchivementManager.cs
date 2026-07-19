using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AchivementManager : MonoBehaviour
{
    public Image firstStack;
    public Image stack10;
    public Image stack50;
    public Image stack100;
    public Image stack250;
    public Image stack500;
    public Image kingStack;
    public Image unbelievableStack;
    public Image perfectStack;

    void Start()
    {
        CheckAchievement(firstStack, "FirstStack");
        CheckAchievement(stack10, "10Stacks");
        CheckAchievement(stack50, "50Stacks");
        CheckAchievement(stack100, "100Stacks");
        CheckAchievement(stack250, "250Stacks");
        CheckAchievement(stack500, "500Stacks");
        CheckAchievement(kingStack, "KingStack");
        CheckAchievement(unbelievableStack, "UnbelievableStack");
        CheckAchievement(perfectStack, "PerfectStack");
    }

    void CheckAchievement(Image img, string key)
    {
        if (PlayerPrefs.GetInt(key, 0) == 0)
        {
            img.color = Color.gray;
        }
        else
        {
            img.color = Color.white;
        }
    }

    public void Exit_Clicked()
    {
        SceneManager.LoadScene("Main");
    }

    public void Info_Clicked()
    {
        SceneManager.LoadScene("info");
    }
}