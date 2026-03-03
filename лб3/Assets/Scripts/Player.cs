using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float movementSpeed = 5f;

    
    [SerializeField] private Transform cameraTransform;
    private Rigidbody rb;

    public float jumpForce = 5f; 
    public Transform groundCheck; 
    public float groundDistance = 0.4f;
    public LayerMask groundMask; 
    private bool isGrounded;


    private float yRotation = 0f; 
    private float xRotation = 0f;

    public float ammoUIMax;
    public float ammoUIThis;
    public int scopeUI;

    [SerializeField] private float ammoMax = 13;
    [SerializeField] private float ammoThis = 13;
    [SerializeField] private int scope = 0;

    [SerializeField] private Animator Pistanimator;
    [SerializeField] private Animator Slider;
    [SerializeField] private Animator Magazine;

    private float TimeAmShoot = 0f;
    private float TimeAmReload = 0f;


    [SerializeField] private float range = 100f;
    [SerializeField] private Camera fpsCamera;

    private float reshoot=0f;
    private float reload = 0f;
    private bool isreloading = false;   

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void UIUpdate()
    {
        ammoUIMax = ammoMax;
        ammoUIThis = ammoThis;
        scopeUI = scope;
    }
    void PreJump()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }
    void Jump()
    {
        
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z); 
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
    void AnimateControll()
    {
        
        if(TimeAmShoot <= 0)
        {
            Pistanimator.SetBool("Attack", false);
            Slider.SetBool("Attack", false);
        }
        else if (TimeAmShoot >0)
        {
            TimeAmShoot -= Time.deltaTime;
        }

        if (TimeAmReload <= 0)
        {
            Pistanimator.SetBool("Reload", false);
            Magazine.SetBool("Reload", false);
        }
        else
        {
            TimeAmReload -= Time.deltaTime;
        }

        
    }

    void Reloading()
    {
        if (isreloading == true && reload <=0)
        {
            ammoThis = ammoMax;
            isreloading = false;
        }
        
    }

    void Shoot()
    {
        Pistanimator.SetBool("Attack",true);
        Slider.SetBool("Attack", true);
        TimeAmShoot = 0.25f;
        RaycastHit hit;


        if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.forward, out hit, range))
        {
            Target target = hit.transform.GetComponent<Target>();
            if (target != null && target.gameObject.tag == "act")
            {
                target.gameObject.tag = "die";
                scope++;
            }

        }
        reshoot = 0.5f;
        ammoThis--;
        
    }

    void Reload()
    {
        TimeAmReload = 0.5f;
        Pistanimator.SetBool("Reload", true);
        Magazine.SetBool("Reload", true);
        reload = 0.8f;
        isreloading = true;
    }

    void Key()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        
        yRotation += mouseX;
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); 
        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
    void KeyFU()
    {
        PreJump();
        if (Input.GetMouseButtonDown(0))
        {
            if (ammoThis > 0)
            {
                if(reshoot <=0&& reload <= 0)
                    Shoot();
            }
            
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            if(reload <=0 && reshoot <= 0)
                Reload();
        }
        reshoot -=Time.deltaTime;
        reload -= Time.deltaTime;   

        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorizontal, 0f, moveVertical);        
        movement = transform.TransformDirection(movement) * movementSpeed;
        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);
    }

    private void FixedUpdate()
    {
        Key();
    }

    // Update is called once per frame
    void Update()
    {
        Reloading();
        AnimateControll();
        UIUpdate();
        KeyFU();
    }
}
