using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio4 : MonoBehaviour
{
    public int StartingNumber = 23;      //variabile membro utilizzabile in tutta la class

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Il numero di partenza è:" + StartingNumber);           //stampa del numero di partenza
        Debug.Log("Il primo numero successivo è:" + ++StartingNumber);    //prima incrementa poi stampa numero
        Debug.Log("Il secondo numero successivo è:" + ++StartingNumber);  

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
