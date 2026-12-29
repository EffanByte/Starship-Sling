using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slingshot : MonoBehaviour
{
    public float forceMultiplier = 10f; // Adjustable force multiplier
    public GameObject arrowPrefab; // Reference to the arrow prefab
    private ArrowScript arrowScript; // Instance of the arrow script
    private Animator animator; // Reference to the Animator component
    public GraphicRaycaster graphicRaycaster; // Reference to the GraphicRaycaster component
    public EventSystem eventSystem; // Reference to the EventSystem component
    public GameObject backgroundImage; // Reference to the Background Image element
    public string jumpAnimationName = "Jump"; // Name of the jump animation
    private float jumpAnimationDuration = 1f; // Duration of the animation
    public static bool usingSling = false;
    private Vector3 initialMousePosition;
    private Vector3 finalMousePosition;
    private float distance;
    private Rigidbody rb;
    private Vector3 defaultLaunch;
    private bool FirstTrigger;
    private bool playerShot = false; // Referenced in Player Manager to control Oxygen Count
    public static bool blaster = false;

    public GameObject boot1;
    public GameObject boot2;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>(); // Get the Animator component from the child
        FirstTrigger = true;
        defaultLaunch = new Vector3(0, 1f, 0);

        // Ensure Rigidbody settings
        rb.useGravity = false;
        rb.linearDamping = 0;
        rb.angularDamping = 0;

        // Instantiate the arrow and disable it initially
        GameObject arrowInstance = Instantiate(arrowPrefab, transform.position, Quaternion.identity);
        arrowInstance.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        arrowScript = arrowInstance.GetComponent<ArrowScript>();
        arrowScript.SetTarget(transform);
        arrowScript.SetInvisible();
    }

    void Update()
    {
        if (blaster)
        {
            animator.SetBool("Shoot", blaster);
            blaster = false;
        }

        if (Input.GetMouseButtonDown(0))
        {
            usingSling = true;
            if (!IsPointerOverUIElement() || IsPointerOverBackgroundImage())
            {
                FindObjectOfType<AudioManager>().Play("Aim");
                initialMousePosition = Input.mousePosition;
                if (arrowScript != null)
                {
                    arrowScript.SetVisible();
                }

                if (!FirstTrigger)
                {
                    Vector3 slowedVelocity = rb.linearVelocity / 10f;
                    rb.linearVelocity = slowedVelocity;
                }
                else
                {
                    FirstTrigger = false;
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (!IsPointerOverUIElement() || IsPointerOverBackgroundImage())
            {
                usingSling = false;
                finalMousePosition = Input.mousePosition;
                if (Player.oxygenCounter > -3)
                {
                    HandleJumpAnimation();
                    Launch();
                    FindObjectOfType<AudioManager>().Play("Launch");
                }

                arrowScript.SetInvisible();
                RotateToJumpDirection();
            }
        }


        if (Input.GetMouseButton(0))
        {
            if (!IsPointerOverUIElement() || IsPointerOverBackgroundImage())
            {
                Vector3 currentMousePosition = Input.mousePosition;
                arrowScript.UpdateArrow(initialMousePosition, currentMousePosition);
            }
        }

        if (!Input.GetMouseButton(0))
        {
            arrowScript.SetInvisible();
        }

        RotateInDirectionOfTravel();
    }

    void Launch()
    {
        shotTrue();
        Vector3 initialWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(initialMousePosition.x, initialMousePosition.y, Camera.main.nearClipPlane + 10f));
        Vector3 finalWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(finalMousePosition.x, finalMousePosition.y, Camera.main.nearClipPlane + 10f));
        distance = Vector3.Distance(initialWorldPosition, finalWorldPosition);
        distance = Mathf.Clamp(distance, 0, 3f);

        if (distance == 0)
        {
            rb.AddForce(defaultLaunch * forceMultiplier, ForceMode.Impulse);
            return;
        }

        Vector3 direction = initialWorldPosition - finalWorldPosition;
        direction.z = 0;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float radian = angle * Mathf.Deg2Rad;
        direction = new Vector3(Mathf.Cos(radian), Mathf.Sin(radian), 0);

        rb.AddForce(direction.normalized * distance * forceMultiplier, ForceMode.Impulse);
        
        boot1.SetActive(true);
        boot2.SetActive(true);
        Invoke("DisableTrail", 0.5f);
    }

    void RotateToJumpDirection()
    {
        Vector3 initialWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(initialMousePosition.x, initialMousePosition.y, Camera.main.nearClipPlane + 10f));
        Vector3 finalWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(finalMousePosition.x, finalMousePosition.y, Camera.main.nearClipPlane + 10f));
        Vector3 direction = initialWorldPosition - finalWorldPosition;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public bool isShot()
    {
        return playerShot;
    }

    public void shotTrue()
    {
        playerShot = true;
    }

    public void shotFalse()
    {
        playerShot = false;
    }

    private bool IsPointerOverUIElement()
    {
        PointerEventData eventData = new PointerEventData(eventSystem);
        eventData.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        graphicRaycaster.Raycast(eventData, results);
        return results.Count > 0;
    }

    private bool IsPointerOverBackgroundImage()
    {
        PointerEventData eventData = new PointerEventData(eventSystem);
        eventData.position = Input.mousePosition;
        List<RaycastResult> results = new List<RaycastResult>();
        graphicRaycaster.Raycast(eventData, results);
        foreach (RaycastResult result in results)
        {
            if (result.gameObject == backgroundImage)
            {
                return true;
            }
        }
        return false;
    }

    void RotateInDirectionOfTravel()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            Vector3 direction = rb.linearVelocity.normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Reflect the velocity upon collision
        foreach (ContactPoint contact in collision.contacts)
        {
            Vector3 reflectedVelocity = Vector3.Reflect(rb.linearVelocity, contact.normal);
            rb.linearVelocity = reflectedVelocity;
            break;
        }
        
        FindObjectOfType<AudioManager>().Play("Bounce");
    }
    private void HandleJumpAnimation()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        
        if (stateInfo.IsName(jumpAnimationName))
        {
            // Check if animation is already playing
            if (stateInfo.normalizedTime < 1f)
            {
                // Animation is already playing
                animator.Play(jumpAnimationName, -1, 0.4f); // Restart animation from the halfway point
            }
            else
            {
                // Animation is not playing, so play it from the start
                animator.Play(jumpAnimationName, -1, 0f); // Play animation from the start
            }
        }
        else
        {
            // Start the animation
            animator.SetTrigger(jumpAnimationName);
        }
    }

    private void DisableTrail()
    {
        boot1.SetActive(false);
        boot2.SetActive(false);
    }
}
