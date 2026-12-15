using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{

    int CurrentHealth; //An Integer, which means whole numbers. Use int to specify that you want your variable to contain only whole numbers.
    public int MaxHealth = 3; //Here we set our Maxhealth, by making it public we change the variable to be anything in the inspector
    
    void Start()
    {
        CurrentHealth = MaxHealth; //Here we set our CurrentHealth to be our current Maxhealth, which we can set up in our public int
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision) //
    {
        if (collision.collider.CompareTag("Enemy")) //Here we check if the Player collides with an object that has the tag "Enemy"
        {
            CurrentHealth -= 1; //Here we take our Currenthealth and minus it with 1, if we hit an object with tag "Enemy". Note that if we say CurrentHealth = -1, we would set our Currenthealth to -1
        }
        if (CurrentHealth <= 0) // Here we check if our health is smaller or equal with 0
        {
            SceneManager.LoadScene(0); //If our health is lower than 0, we reload the scene.
        }
    }
}
