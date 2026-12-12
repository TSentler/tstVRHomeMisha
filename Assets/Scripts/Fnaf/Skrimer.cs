using UnityEditor.Rendering;
using UnityEngine;

public class Skrimer : MonoBehaviour
{
    public GameObject SkeamCanwas;
    public AudioSource SkrimerAudio;
    public float time = 2;
    public float counter = 0;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Skream();
        }

        if (counter>0) 
        {
            counter -= Time.deltaTime;
            if (counter <= 0)
            {
                SkeamCanwas.SetActive(false);
                SkrimerAudio.Stop();

            }
        }
    }

    public void Skream()
    {
        SkeamCanwas.SetActive(true);
        SkrimerAudio.Play();
        counter = time;
    }
}
