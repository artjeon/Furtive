using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public int treasures = 0;
    public Text txt;

    public float moveSpeed = 5;
    public float acceleration = 10;
    public float deceleration = 10;

    Rigidbody rb;
    Vector3 targetVelocity;

    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public float treasureDistance = 2f;
    public Text pressETxt;
    private GameObject nearestTreasure;

    public Collider exitCol; 

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pressETxt.text = "";
    }

    void FixedUpdate()
    {
            txt.text = "tesouros roubados: " + treasures + "/17";


            float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = new Vector3(h, 0f, v).normalized;

        targetVelocity = inputDir * moveSpeed;

        float lerpFactor = (inputDir.magnitude > 0.01f ? acceleration : deceleration) * Time.fixedDeltaTime;
        rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVelocity, lerpFactor);

        UpdateAnim(h, v);
        TreasureInteraction();
    }

    void UpdateAnim(float h, float v)
    {
        int direcao = 0;

        if (v > 0.1f) direcao = 3;
        else if (v < -0.1f) direcao = 1;
        else if (Mathf.Abs(h) > 0.1f) direcao = 2;

        animator.SetInteger("direcao", direcao);

        if (h > 0.1f) spriteRenderer.flipX = true;
        else if (h < -0.1f) spriteRenderer.flipX = false;
    }

    void TreasureInteraction()
    {
        nearestTreasure = FindNearestTreasure();

        if (nearestTreasure != null && Vector3.Distance(transform.position, nearestTreasure.transform.position) <= treasureDistance)
        {
            pressETxt.text = "Aperte E para coletar o tesouro";

            if (Input.GetKeyDown(KeyCode.E))
            {
                Destroy(nearestTreasure);
                treasures++;
                pressETxt.text = "";
            }
        }
        else
        {
            if (treasures < 17)
                pressETxt.text = "";
            else
                pressETxt.text = "volte para a entrada para fugir";
        }
    }

    GameObject FindNearestTreasure()
    {
        GameObject[] treasuresInScene = GameObject.FindGameObjectsWithTag("treasure");
        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject t in treasuresInScene)
        {
            float dist = Vector3.Distance(transform.position, t.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = t;
            }
        }
        return closest;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other == exitCol && treasures >= 17)
        {
            EndGame();
        }
    }

    void EndGame()
    {
       Debug.Log("gg");
        UnityEngine.SceneManagement.SceneManager.LoadScene("menu");
    }
}
