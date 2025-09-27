using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "NewAction", menuName = "ActionCommand/Toy")]
public class Toy : GameAction
{
    public override void Activate()
    {
        switch (_name)
        {
            case "Rug":
                GameManager.instance.LoadPlayScene("RugToy");
                GameManager.instance.UnloadPlayScene("LaserTag");
                break;
            case "Laser":
                GameManager.instance.LoadPlayScene("LaserTag");
                GameManager.instance.UnloadPlayScene("RugToy");
                break;
        }
    }
}
