using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;     
    public Vector3 offset;       //offset da camera
    public float smoothSpeed = 5f; // suavizacao

    private float fixedY; 

    void Start()
    {
        // guarda o y da camera pra n mudar a altura
        fixedY = transform.position.y;
    }

    void LateUpdate()
    {
        // segue o player com o offset
        Vector3 targetPos = new Vector3(player.position.x, fixedY, player.position.z) + offset;
        // lerp pra deixar mais suave o movimento
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
}
