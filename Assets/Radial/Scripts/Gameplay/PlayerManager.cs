using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static Transform Player { get; private set; }
    public static GameObject PlayerObject { get; private set; }

    public static PlayerController Controller { get; private set; }

    private void Awake()
    {
        PlayerObject = GameObject.FindGameObjectWithTag("Player");

        if (!PlayerObject)
        {
            Debug.LogError("Player not found! Make sure Player has the Player tag.");
            return;
        }

        Player = PlayerObject.transform;
        Controller = PlayerObject.GetComponent<PlayerController>();
    }

    private void OnDestroy()
    {
        Player = null;
        PlayerObject = null;
        Controller = null;
    }
}