using UnityEngine;

public class EventTester : MonoBehaviour
{
    public void JumpMessage() => Debug.Log("Salto ejecutado!");
    public void LandMessage() => Debug.Log("Aterrizaje detectado!");
    public void MoveMessage() => Debug.Log("Jugador en movimiento!");
}
