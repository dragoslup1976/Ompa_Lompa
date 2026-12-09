using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonAleatoire : MonoBehaviour
{
    [SerializeField] AudioClip son;

    [Header("Attente entre deux lectures (secondes)")]
    [SerializeField, Min(0.1f)] float attenteMin = 5f;
    [SerializeField, Min(0.1f)] float attenteMax = 15f;

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
    }

    void OnEnable() => StartCoroutine(Jouer());

    void OnDisable() => source.Stop();

    IEnumerator Jouer()
    {
        if (son == null) yield break;

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(attenteMin, Mathf.Max(attenteMin, attenteMax)));

            source.clip = son;
            source.Play();

            yield return new WaitForSeconds(son.length);   // tout le son est joué
        }
    }
}