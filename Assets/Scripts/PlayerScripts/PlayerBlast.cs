using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerBlast : MonoBehaviour
{
    [Header("References")]
    public ConceptBrief brief;          // drag ConceptBriefData here
    public GameObject blastPrefab;      // drag the OpticBlast prefab here
    public Transform firePoint;         // empty child at the glasses

    [Header("Tuning")]
    public float blastSpeed = 14f;
    public float recoilForce = 6f;

    private Rigidbody2D rb;
    private Camera mainCam;
    private float currentHeat;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            FireBlast();
        }
    }

    void FireBlast()
    {
        // Lockout: this blast would push heat past the ceiling
        if (currentHeat + brief.standardBlastCost > brief.baseMaxVisorHeat)
        {
            Lockout();
            return;
        }

        // Aim toward the mouse
        Vector2 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mouseWorld - (Vector2)firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Spawn the beam. Its own script handles its lifetime.
        GameObject blast = Instantiate(blastPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        Rigidbody2D blastRb = blast.GetComponent<Rigidbody2D>();
        blastRb.linearVelocity = dir * blastSpeed;   // use .velocity on Unity versions before 6

        // Recoil pushes the player the opposite way
        rb.AddForce(-dir * recoilForce, ForceMode2D.Impulse);

        currentHeat += brief.standardBlastCost;
    }

    // Called by coolant stations and containment nodes
    public void VentHeat()
    {
        currentHeat = Mathf.Max(0, currentHeat - brief.heatVentedPerNode);
    }

    void Lockout()
    {
        Debug.Log("Thermal lockout!");
        // TODO: knock out Arthur and reload the checkpoint
    }
}