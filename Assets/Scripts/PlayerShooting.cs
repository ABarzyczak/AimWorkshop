using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    private GameManager gameManager;

    [Header("Settings")]
    public float range = 100f;

    [Header("References")]
    public Camera cam;

    [Header("Recoil Settings")]
    [SerializeField] private float recoilX = -2f;
    [SerializeField] private float snappiness = 3f;
    [SerializeField] private float returnSpeed = 4f;

    private Vector3 currentRotation;
    private Vector3 targetRotation;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        // 1. Check if the game is active
        if (!gameManager.isGameActive || Time.timeScale == 0)
        {
            return;
        }

        // 2. ALWAYS handle the smoothing of the rotation every frame
        targetRotation = Vector3.Lerp(targetRotation, Vector3.zero, returnSpeed * Time.deltaTime);
        currentRotation = Vector3.Lerp(currentRotation, targetRotation, snappiness * Time.deltaTime);

        // This applies the recoil rotation to the object this script is on
        transform.localRotation = Quaternion.Euler(currentRotation);

        // 3. Handle Shooting input
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // Add the kick when we fire
        targetRotation += new Vector3(recoilX, Random.Range(-1.5f, 1.5f), Random.Range(-0.5f, 0.5f));

        // Raycast logic
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range))
        {
            Target target = hit.transform.GetComponent<Target>();

            if (target != null)
            {
                target.OnHit();
                gameManager.AddScore();
            }
        }
    }
}