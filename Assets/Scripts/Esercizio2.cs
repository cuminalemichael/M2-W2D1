using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio2 : MonoBehaviour
{
    // Dichiarare quattro variabili intere impostabile in inspector
    [SerializeField] int a;
    [SerializeField] int b;
    [SerializeField] int c;
    [SerializeField] int d;

    // Start is called before the first frame update
    void Start()
    {
        int somma = a + b + c + d;     //dichiarazione variabile somma
        Debug.Log("Somma:" + somma);

        int moltiplicazione = a * b * c * d;     //dichiarazione variabile Moltiplicazione
        Debug.Log("Moltiplicazione:" + moltiplicazione);

        int media = somma / 4;     //dichiarazione variabile media
        Debug.Log("Media:" + media);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
