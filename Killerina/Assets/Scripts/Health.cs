using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;   
    [SerializeField] private bool isPlayer;
    [SerializeField] private bool isBoss;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Animator transitionAnimator;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage = 1)
    {
        currentHealth -= damage;

        print($"{gameObject.name} recibió {damage} de daño. Vidaq restante: {currentHealth}");
        if (currentHealth <= 0)
        {
            
            Die();
        }
    } 

    public void Die()
    {

        transitionAnimator.SetBool("Move", true);
       

        if(isBoss)
        {
            winPanel.SetActive(true);
        }
        
        if(!isPlayer)
        {
            Destroy(gameObject);
        }
    }
}