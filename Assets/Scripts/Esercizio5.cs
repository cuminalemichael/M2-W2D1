using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio5 : MonoBehaviour
{
    public int StartingNumber = 24;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Il numero di partenza è:" + StartingNumber);           //stampa del numero di partenza
        Debug.Log("Il primo numero precedente è:" + --StartingNumber);    //prima diminuisce poi stampa numero
        Debug.Log("Il secondo numero precedente è:" + --StartingNumber);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
