using System.Collections.Generic;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    public Vector3 angleA;
    public Vector3 angleB;
    public float rotationSpeed = 2f;
    public float waitTime = 2f;

    public Collider triggerZone;

    public Renderer cameraRenderer;
    public Renderer visionConeRenderer;

    public Material cameraNormalMaterial;
    public Material cameraDetectedMaterial;
    public Material coneNormalMaterial;
    public Material coneDetectedMaterial;


    private bool movAngB = true;
    private float waitTimer = 0f;
    private Transform player;

    private void Start()
    {
        SetDetected(false);
    }

    private void Update()
    {

            Patrol();
    }

    private void Patrol()
    {
        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Quaternion targetRotation = Quaternion.Euler(movAngB ? angleB : angleA);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime * 100f
        );

        if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
        {
            movAngB = !movAngB;
            waitTimer = waitTime;
        }
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            OnPlayerDetected();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = null;
            OnPlayerLost();
        }
    }

    private void OnPlayerDetected()
    {
        Debug.Log("jogador detectado");
        SetDetected(true);

    }

    private void OnPlayerLost()
    {
        Debug.Log("perdeu o jogador");
        SetDetected(false);
    }

    private void SetDetected(bool detected)
    {
            cameraRenderer.material = detected ? cameraDetectedMaterial : cameraNormalMaterial;
            visionConeRenderer.material = detected ? coneDetectedMaterial : coneNormalMaterial;

        if (detected)
        {
            Invoke("ResetGame", 0.7f);
        }

    }

    private void ResetGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}
