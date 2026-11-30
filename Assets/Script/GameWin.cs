using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class GameWin : MonoBehaviour
{
    //variables

    SpriteRenderer image;

    public static bool playerWon;
    void Start()
    {
        playerWon = false;
        image = GetComponent<SpriteRenderer>();
        image.enabled = false;
    }

    void Update()
    {
        if (playerWon == true)
        {
            image.enabled = true;
        }
    }
}