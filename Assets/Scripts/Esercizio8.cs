using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio8 : MonoBehaviour
{
    [SerializeField] private int vote;
    // Start is called before the first frame update
    void Start()
    {
        if (vote == 10)
        {
            Debug.Log("A+");
        }
        else if (vote == 9)
        {
            Debug.Log("A");
        }
        else if (vote == 7 || vote == 8)
        {
            Debug.Log("B");
        }
        else if (vote == 6)
        {
            Debug.Log("C");
        }
        else if (vote == 5)
        {
            Debug.Log("D");
        }
        else if (vote <= 4 && vote >= 0)
        {
            Debug.Log("F");
        }
        else if (vote > 10 || vote < 0)
        {
            Debug.LogWarning("Invalid vote");
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
