using UnityEngine;

public class GameController : MonoBehaviour
{
    private void Start()
    {
        Services.Game.Play();
        Services.UI.Get<GameUI>().Show();
    }
    
    private void OnDestroy()
    {
        Services.UI.Get<GameUI>().Hide();
    }
}