using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{

    int CurrentHealth;
    public int MaxHealth = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentHealth = MaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            CurrentHealth -= 1;
        }
        if (CurrentHealth <= 0)
        {
            SceneManager.LoadScene(0);
        }
    }
}
