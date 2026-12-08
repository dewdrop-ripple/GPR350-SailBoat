using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;


// Made by Logan
public class SC_PlayerInputManager : MonoBehaviour
{
    [SerializeField] private GameObject[] mPlayerPrefabs;
    [SerializeField] private Transform[] mSpawnPoints;

    private bool player1HasJoined = false;
    private bool player2HasJoined = false;
    private List<Gamepad> joinedGamepads = new List<Gamepad>();



    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null) 
        {
            if (!player1HasJoined && Keyboard.current.qKey.wasPressedThisFrame)
            {
                var player = PlayerInput.Instantiate(mPlayerPrefabs[0], controlScheme: "QEAD", pairWithDevice: Keyboard.current);
                player.transform.position = mSpawnPoints[0].position;

                player1HasJoined = true;
            }

            if (!player2HasJoined && Keyboard.current.uKey.wasPressedThisFrame)
            {
                var player = PlayerInput.Instantiate(mPlayerPrefabs[1], controlScheme: "UOJL", pairWithDevice: Keyboard.current);
                player.transform.position = mSpawnPoints[1].position;

                player2HasJoined = true;
            }
        }

        foreach (var gamePad in Gamepad.all)
        {
            if (!gamePad.buttonSouth.wasPressedThisFrame || joinedGamepads.Contains(gamePad)) continue;

            if (!player1HasJoined)
            {
                var player = PlayerInput.Instantiate(mPlayerPrefabs[0], controlScheme: "Gamepad", pairWithDevice: gamePad);
                player.transform.position = mSpawnPoints[0].position;
                player1HasJoined = true;
                joinedGamepads.Add(gamePad);
            }
            else if (!player2HasJoined)
            {
                var player = PlayerInput.Instantiate(mPlayerPrefabs[1], controlScheme: "Gamepad", pairWithDevice: gamePad);
                player.transform.position = mSpawnPoints[1].position;
                player2HasJoined = true;
                joinedGamepads.Add(gamePad);
            }
        }
    }
}
