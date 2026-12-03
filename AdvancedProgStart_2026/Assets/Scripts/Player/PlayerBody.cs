using System;
using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using Unity.VisualScripting;

public class PlayerBody : MonoBehaviour
{
    #region Fields and Variables
    [Header("References")]
    [SerializeField] private Transform fireLocation;
    [SerializeField] Sword sword;
    [SerializeField] Grapple grapple;
    [SerializeField] CinemachineCamera cam;

    [Space(10)]
    [Header("Speed")]
    [SerializeField] private float moveSpeed = 5f;

    [Space(10)]
    [Header("FOVs")]
    public float grappleFov = 95f;
    public float normalFov = 80f;

    [HideInInspector]public bool activeGrapple = false;
    private Rigidbody rb;
    private Vector3 velocityToSet;
    private Vector3 velocity;
    private Grapple g;

    [SerializeField] private GameObject turret;
    [HideInInspector] public Transform Turret { get { return turret.transform; } }

    [SerializeField] private ParticleSystem slash;
    [SerializeField] private ParticleSystem zoom;

    private bool isDead;
    public bool canMove = true;
    [SerializeField]private float maxHealth = 100f;
    private float health;
    public float Health => health;

    Vector2 moveInput;
    public Vector2 MoveInout
    {
        get
        {
            return moveInput;
        }
    }

    private GameObject mesh;

    [HideInInspector] public Animator anim;
    private ManFisherAnimEventHandler handler;

    [SerializeField] private int cubesPerAxis = 10;
    [SerializeField] private float force = 300f;
    [SerializeField] private float radius = 2f;

    PLayerSounds playerSounds;

    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        velocity = Vector3.zero;
        health = maxHealth;
        isDead = false;
    }

    private void Start()
    {
        cam.Lens.FieldOfView = normalFov;
        handler = GetComponentInChildren<ManFisherAnimEventHandler>();
        handler.player = this;
        mesh = this.transform.GetChild(0).gameObject;
        playerSounds = GetComponent<PLayerSounds>();
    }

    private void OnEnable()
    {
        GameEvents.OnGameReset += GameReset;
    }

    private void OnDisable()
    {
        GameEvents.OnGameReset -= GameReset;
    }

    public void GameReset()
    {
        activeGrapple = false;
        health = maxHealth;
        isDead = false;
        canMove = true;
        StatManager.Instance.ResetStats();
        mesh.SetActive(true);
        playerSounds.GameReset();
        StartCoroutine(UIManager.Instance.UpdateHealth(0f, 1f, 0.1f));
    }

    private void Update()
    {
        if(health <= 0 && !isDead)
        {
            StartCoroutine(Death());
        }
    }

    private void FixedUpdate()
    {
        if (!canMove) return;
        Debug.Log("I can move");
        if (!activeGrapple)
        {
            //get the relative forward and right of the player and add the inputs
            Vector3 relativeForward = transform.forward * moveInput.y;
            Vector3 relativeRight = transform.right * moveInput.x;

            //create the relative angle to move
            Vector3 relativeAngle = relativeForward + relativeRight;

            //move the player by angle to move, move speed, the speedBoost, and fixed delta time
            Vector3 moveDir = new Vector3(relativeAngle.x, 0, relativeAngle.z) * moveSpeed * StatManager.Instance.SpeedBoost * Time.fixedDeltaTime;

            //Add movement to velocity to converse momentum
            rb.linearVelocity += moveDir;

            anim.SetFloat("Speed", moveDir.magnitude);
            UIManager.Instance.UpdateSpeed(Mathf.Round(moveDir.magnitude * 100f) / 10f);

            if (moveDir.magnitude > 1.25f && !zoom.isPlaying)
            {
                zoom.Play();
            }
            else if (moveDir.magnitude < 1.25f && zoom.isPlaying)
            {
                zoom.Stop();
            }
        }
        anim.SetBool("InAir", !IsGrounded());
    }

    /// <summary>
    /// this spawns the hitbox for the sword and will eventually animate the sword
    /// </summary>
    public void Swipe()
    {
        //creates a reference to the sword
        Sword s = sword;

        if(s != null)
        {
            //spawns sword if null
            s = Instantiate(s.gameObject, fireLocation.position, Quaternion.identity, fireLocation).GetComponent<Sword>();
            s.transform.rotation = turret.transform.rotation;
            s.gameObject.SetActive(true);
            slash.Play();
            playerSounds.PlaySword();

            if(g != null)
            {
                //if the grapple exsists in the scene, stop it from pulling you and allow yourself to regrapple
                g.StopGrapple();
                activeGrapple = false;
            }
        }
    }

    /// <summary>
    /// updates the turret's aim direction
    /// </summary>
    /// <param name="dir"> a direction to aim to</param>
    public void UpdateTurret(Vector3 dir)
    {
        //normalizes the direction
        dir.Normalize();

        //sets the turret and fire location to the direction
        turret.transform.forward = dir;
        fireLocation.forward = dir;
        
        //rotates the rigidbody to face the direction
        Quaternion deltaRot = Quaternion.Euler(dir * Time.deltaTime);
        rb.MoveRotation(rb.rotation * deltaRot);
    }

    /// <summary>
    /// sets the move input direction
    /// </summary>
    /// <param name="dir">the input direction</param>
    public void UpdateMove(Vector2 dir)
    {
        moveInput = dir;
    }

    /// <summary>
    /// fires the grappling hook
    /// </summary>
    public void Fire()
    {
        //if the grappling hook is already out, dont launch a new one
        if (activeGrapple) return;

        //the direction of the grappling hook to be shot from normalized
        Vector3 dir = fireLocation.forward;
        dir.Normalize();

        //assigning the grapple to exsist
        g = grapple;

        if(g != null)
        {
            //if the grapple exsists, instatiate it
            g = Instantiate(g.gameObject, fireLocation.position, Quaternion.identity).GetComponent<Grapple>();
            g.gameObject.SetActive(true);
            g.UpdateDirection(dir);
            g.UpdateStartPoint(fireLocation);
            g.UpdateBody(this);
            g.StartGrapple();
        }
    }

    /// <summary>
    /// calculates the launch of the player when they are grappled
    /// </summary>
    /// <param name="startPoint"> the current location of the player</param>
    /// <param name="endPoint">the location where the grappling hook caught</param>
    /// <param name="trajectoryHeight">the amount of height the player goes above the highest point of the grapple</param>
    /// <returns> a vector 3 that holds the path of travel</returns>
    private Vector3 CalculateLaunch(Vector3 startPoint, Vector3 endPoint, float trajectoryHeight)
    {
        //sets gravity
        float gravity = Physics.gravity.y;

        //calculates the displacements
        float displacementY = endPoint.y - startPoint.y;
        Vector3 displacementXZ = new Vector3(endPoint.x - startPoint.x, 0f, endPoint.z - startPoint.z);

        //using the displacements, calculates the velocity
        Vector3 velocityY = Vector3.up * Mathf.Sqrt(-2 * gravity * trajectoryHeight);
        Vector3 velocityXZ = displacementXZ / (Mathf.Sqrt(-2 * trajectoryHeight / gravity) + Mathf.Sqrt(2 * (displacementY - trajectoryHeight) / gravity));

        //returns the components as one vector
        return velocityXZ + velocityY;
    }

    /// <summary>
    /// sets the arc the player will travel on
    /// </summary>
    /// <param name="targetPosition"> the location where the grappling hook caught</param>
    /// <param name="trajectoryHeight"> the amount of hieght the player goes above the highest point of the grapple</param>
    public void JumpToPosition(Vector3 targetPosition, float trajectoryHeight)
    {
        activeGrapple = true;

        //calls the calculate Lauch function
        velocityToSet = CalculateLaunch(transform.position, targetPosition, trajectoryHeight);

        Invoke("SetVelocity", 0.1f);
    }

    /// <summary>
    /// adds the velocity without losing momentum
    /// </summary>
    private void SetVelocity()
    {
        rb.linearVelocity += velocityToSet;
    }

    /// <summary>
    /// Changes the FOV of the camera
    /// </summary>
    /// <param name="goalFov">the fov that will be acheived</param>
    /// <param name="transitionTime">the time it will take to acheive that fov</param>
    /// <returns>a change in FOV over time</returns>
    public IEnumerator ChangeFov(float goalFov, float transitionTime)
    {
        float currFov = cam.Lens.FieldOfView;
        float time = 0f;

        while(time < transitionTime)
        {
            cam.Lens.FieldOfView = Mathf.Lerp(currFov, goalFov, time/transitionTime);
            time += Time.deltaTime;
            yield return null;
        }

        cam.Lens.FieldOfView = goalFov;
    }

    private bool IsGrounded() => Physics.Raycast(transform.position, -Vector3.up, 2f);

    private IEnumerator Death()
    {
        isDead = true;
        canMove = false;
        playerSounds.PlayDeath();
        deathTime();
        yield return new WaitForSeconds(7);
        GameManager.Instance.PlayerDeath();
    }

    public void UpdateHealth(float damage)
    {
        float oldHeath = health;

        health = Mathf.Max(0, health - damage);

        StartCoroutine(UIManager.Instance.UpdateHealth(oldHeath/maxHealth, health/maxHealth , 1f));
    }

    private void deathTime()
    {
        mesh.SetActive(false);

        MakeCubes();
    }

    void MakeCubes()
    {
        for(int x = 0; x < cubesPerAxis; x++)
        {
            for(int y = 0; y < cubesPerAxis; y++)
            {
                for(int z = 0; z < cubesPerAxis; z++)
                    CreateCube(new Vector3(x, y, z));
            }
        }
    }

    void CreateCube(Vector3 coordinates)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

        Renderer rd = this.GetComponent<Renderer>();
        rd.material = GetComponent<Renderer>().material;

        cube.transform.localScale = transform.localScale / cubesPerAxis;

        Vector3 firstCube = transform.position - transform.localScale / 2 + cube.transform.localScale / 2;
        cube.transform.position = firstCube + Vector3.Scale(coordinates, cube.transform.localScale);

        Rigidbody rb = cube.AddComponent<Rigidbody>();
        rb.AddExplosionForce(force, transform.position, radius);

        Destroy(cube, 7f);
    }
}
