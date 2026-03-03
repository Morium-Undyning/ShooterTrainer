using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ammos;
    [SerializeField] private TextMeshProUGUI scope;

    private Player player;
    void Start()
    {
        player = FindFirstObjectByType<Player>();
    }

    void UpdateAmmo()
    {
        ammos.text = player.ammoUIThis+"/"+player.ammoUIMax;
        scope.text ="Scope: "+ player.scopeUI;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateAmmo();
    }
}
