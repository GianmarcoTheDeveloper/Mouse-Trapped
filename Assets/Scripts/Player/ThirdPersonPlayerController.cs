using UnityEngine;

public class ThirdPersonPlayerController : MonoBehaviour, IDamageable
{

    [SerializeField] PlayerData playerData;

    public int health { get; set; }





    public void TakeDamage(int damage)
    {
        
    }



}
