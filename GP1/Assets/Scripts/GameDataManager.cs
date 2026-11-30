
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance;

    public int Health;
    public int CurrentAmmo;
    public int ReserveAmmo;

    private bool hasSavedData = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SavePlayerData(int health, int currentAmmo, int reserveAmmo)
    {
        Health = health;
        CurrentAmmo = currentAmmo;
        ReserveAmmo = reserveAmmo;
        hasSavedData = true;
    }

    public bool HasSavedData()
    {
        return hasSavedData;
    }
}
