using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] public int enyhealth = 5;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Attack"))
        {
          enyhealth -= 1;
            if(enyhealth <= 0)
            {
                Dead();
            }
        }
        
    }

    private void Dead()
    {
        GameObject.Destroy(gameObject); 
    }
}
