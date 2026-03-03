using UnityEngine;

public class TargetActivate : MonoBehaviour
{
    [SerializeField] private Target[] targets;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            foreach (var target in targets)
            {
                target.gameObject.tag = "act";
            }
        } 
    }
}
