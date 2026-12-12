using UnityEngine;

public class sKRIMERtRIGER : MonoBehaviour
{
    public Skrimer skrimer;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        skrimer.Skream();
        gameObject.SetActive(false);
    }

}
