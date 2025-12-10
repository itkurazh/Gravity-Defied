using System;
using System.Collections.Generic;
using UnityEngine;

public class GameContext : ICoreSystem
{
    public Player Player { get; private set; }
    
    public bool IsPaused { get; private set; }
    
    public void Init()
    {
        Player = CreatePlayer();
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void DeInit()
    {
        
    }

    public void Execute()
    {
        if(Player &&  !IsPaused)
            Player.ManualUpdate();

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            IsPaused = !IsPaused;

            if (IsPaused)
            {
                Services.UI.Get<PauseUI>().Show();
                
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Services.UI.Get<PauseUI>().Hide();
                
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }

    private Player CreatePlayer()
    {
        return GameObject.Instantiate(Configs.Get<GameConfig>().PlayerPrefab);
    }
}