// Assets/Scripts/GameManager.cs
using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    private int enemiesAlive;
    public event Action OnGameEnd;

    private void Awake() => Instance = this;

    public void RegisterEnemy() => enemiesAlive++;
    public void UnregisterEnemy()
    {
        enemiesAlive--;
        if (enemiesAlive <= 0)
        {
            OnGameEnd?.Invoke();
            Debug.Log("GAME OVER - All enemies eliminated!");
        }
    }
}