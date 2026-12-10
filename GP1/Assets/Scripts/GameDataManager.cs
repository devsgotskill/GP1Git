using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance;

    public int Health;

    public int CurrentAmmo;
    public int ReserveAmmo;

    public int CurrentScorpionAmmo;
    public int ReserveScorpionAmmo;

    public bool HasScorpion = false;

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


    public void SavePlayerData(
        int health,
        int currentAmmo,
        int reserveAmmo,
        int currentScorpionAmmo,
        int reserveScorpionAmmo)
    {
        Health = health;
        CurrentAmmo = currentAmmo;
        ReserveAmmo = reserveAmmo;
        CurrentScorpionAmmo = currentScorpionAmmo;
        ReserveScorpionAmmo = reserveScorpionAmmo;

        hasSavedData = true;
    }

    public bool HasSavedData()
    {
        return hasSavedData;
    }
    public bool ScorpionUnlocked
    {
        get { return HasScorpion; }
    }
    public void UnlockScorpion()
    {
        HasScorpion = true;
    }
    public void LockScorpion()
    {
        HasScorpion = false;
    }
}
