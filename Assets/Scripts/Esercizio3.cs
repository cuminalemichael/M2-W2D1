using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Esercizio3 : MonoBehaviour
{
    [SerializeField] int a;

    void Start()
    {
        if (a %2 == 0)
        {
            Debug.Log("Il numero è pari");
        }
        else
        {
            Debug.Log("Il numero è dispari");
        }


    }


    
    void Update()
    {
        
    }
}
