using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio6 : MonoBehaviour
{
    [SerializeField] public int a;
    [SerializeField] public int b;
    // Start is called before the first frame update
    void Start()
    {
        if (a > b)
        {
            Debug.Log("Il valore più alto è:" + a);
        }
        else
        {
            Debug.Log("Il valore più alto è:" + b);
        }

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
