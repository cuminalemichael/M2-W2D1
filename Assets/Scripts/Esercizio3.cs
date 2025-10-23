using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class Esercizio3 : MonoBehaviour
{
    [SerializeField] int a;

    void Start()
    {
        if (a %2 == 0)   //condizione da verificare e dentro le graffe soluzione
        {
            Debug.Log("Il numero è pari");
        }
        else    //condizione alternativa se la prima non si risolve
        {
            Debug.Log("Il numero è dispari");
        }


    }


    
    void Update()
    {
        
    }
}
