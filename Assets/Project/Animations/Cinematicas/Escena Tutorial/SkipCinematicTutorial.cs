using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LD_GameManager;
using UnityEngine.UI;

public class SkipCinematicTutorial : MonoBehaviour
{
    public GameObject[] objectsToDisable;
    public GameObject playerCinematic;
    public GameObject btnSkip;

    // Update is called once per frame
    void Update()
    {
        if (!playerCinematic.activeSelf)
        {
            btnSkip.SetActive(false);
        }
        else
        {
            btnSkip.SetActive(true);
        }
    }

    public void Skip()
    {
        // Activar la cámara y el audio del jugador antes de apagar las cámaras de la cinemática
        Polyperfect.Universal.PlayerMovement playerMovement = FindFirstObjectByType<Polyperfect.Universal.PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.EnableMesh();
        }

        GameManager.instance.ChangeGameState(GameState.InGame);
        foreach (GameObject obj in objectsToDisable)
        {
            if (obj != null) obj.SetActive(false);
        }
        playerCinematic.SetActive(false);
    }
}
