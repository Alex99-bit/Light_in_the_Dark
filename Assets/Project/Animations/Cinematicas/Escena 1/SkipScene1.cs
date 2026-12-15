using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LD_GameManager;
using UnityEngine.UI;

public class SkipScene1 : MonoBehaviour
{

    public GameObject cam1, cam2;
    public GameObject playerCinematic;
    public GameObject player;
    public GameObject btnSkip;

    private void Update() {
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
        Polyperfect.Universal.PlayerMovement playerMovement = player != null
            ? player.GetComponentInChildren<Polyperfect.Universal.PlayerMovement>(true)
            : FindFirstObjectByType<Polyperfect.Universal.PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.EnableMesh();
        }

        GameManager.instance.ChangeGameState(GameState.InGame);
        playerCinematic.SetActive(false);
        cam1.SetActive(false);
        cam2.SetActive(false);
    }
}
