using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LD_GameManager;

public class CN1EndEvent : MonoBehaviour
{
    public GameObject ballCN1, playerCN1, cam4;

    public void CN1End(){
        ballCN1.SetActive(false);
        playerCN1.SetActive(false);

        // Activar la cámara y el audio del jugador antes de apagar la cámara de la cinemática
        Polyperfect.Universal.PlayerMovement playerMovement = FindFirstObjectByType<Polyperfect.Universal.PlayerMovement>();
        if (playerMovement != null)
        {
            playerMovement.EnableMesh();
        }
        
        GameManager.instance.ChangeGameState(GameState.InGame);
        cam4.SetActive(false);
    }
}
