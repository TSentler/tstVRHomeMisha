using UnityEngine;

public class Skrimer : MonoBehaviour
{
    public GameObject SkeamCanwas;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SkeamCanwas.SetActive(true);

        }
    }
}
