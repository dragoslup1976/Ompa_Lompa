using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonRiviere : MonoBehaviour
{
    public AudioClip son;
    public float attenteMin = 20f;
    public float attenteMax = 30f;

    IEnumerator Start()
    {
        AudioSource source = GetComponent<AudioSource>();

        while (son != null)
        {
            yield return new WaitForSeconds(Random.Range(attenteMin, attenteMax));
            source.PlayOneShot(son);
            yield return new WaitForSeconds(son.length);
        }
    }
}