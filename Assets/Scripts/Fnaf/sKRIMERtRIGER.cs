using UnityEngine;

public class sKRIMERtRIGER : MonoBehaviour
{
    public Skrimer skrimer;
    private void OnTriggerEnter(Collider other)
    {
        skrimer.Skream();

    }

}
