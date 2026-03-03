using UnityEngine;

public class Target : MonoBehaviour
{
    private Animator Animator;
    [SerializeField] private Material nonAct;
    [SerializeField] private Material Active;
    [SerializeField] private Material Die;

    [SerializeField] private GameObject fullTarget;

    [SerializeField] private bool isTypeMove = false;
    private bool isRight = false;

    [SerializeField] private float TimeGo = 2;
    [SerializeField] private float speed = 2;
    [SerializeField] private float goingtime = 0;
    private Renderer rend;
    void Start()
    {
        Animator = GetComponent<Animator>();
        rend = GetComponent<Renderer>();
    }

    void Move()
    {
        if (isTypeMove)
        {
            if(isRight==false)
            {
                if (goingtime < TimeGo)
                {
                    fullTarget.transform.Translate(Vector3.left * speed * Time.deltaTime);
                    goingtime += Time.deltaTime;
                }else if(goingtime >= TimeGo)
                {
                    isRight=true;
                }
            }
            else
            {
                if (goingtime > 0)
                {
                    fullTarget.transform.Translate(Vector3.right * speed * Time.deltaTime);
                    goingtime -= Time.deltaTime;
                }else if(goingtime <= 0)
                {
                    isRight=false;
                }
            }
            

            
        }
    }

    void Tagging()
    {
        if (tag == "none")
        {
            rend.material=nonAct;
        }
        else if(tag == "act")
        {
            rend.material = Active;
        }else if(tag == "die")
        {
            rend.material = Die;
        }
    }

    
    void FixedUpdate()
    {
        Tagging();
        if (tag=="act")
        {
            Move();
        }
        
    }
}
