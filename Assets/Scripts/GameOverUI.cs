using UnityEngine;

public class GameOverUI : MonoBehaviour
    
{
    public GameObject Slender;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            Debug.Log("triggered ui");
            Slender.SetActive(true);
        }
    }
}
