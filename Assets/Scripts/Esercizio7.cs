using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio7 : MonoBehaviour
{
    [SerializeField] public int a;
    [SerializeField] public int b;
    // Start is called before the first frame update
    void Start()
    {
        if (a < b)
        {
            Debug.Log("Il valore più piccolo è:" + a);
        }
        else
        {
            Debug.Log("Il valore più piccolo è:" + b);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
