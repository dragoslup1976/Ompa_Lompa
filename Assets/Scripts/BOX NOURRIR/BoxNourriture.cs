using UnityEngine;

/// Si la boîte est inclinée, les particules et le son démarrent ; sinon ils s'arrêtent.
[RequireComponent(typeof(AudioSource))]
public class BoxNourriture : MonoBehaviour
{
    [Tooltip("Ton système de particules. Désactive 'Play On Awake' dessus")]
    public ParticleSystem particules;

    AudioSource son;
    bool enCours;
    bool doitVerser = false;

    void Awake()
    {
        son = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (doitVerser == enCours) return;
        enCours = doitVerser;

        if (enCours)
        {
            if (particules != null) particules.Play();
            son.Play();
        }
        else
        {
            if (particules != null) particules.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            son.Stop();
        }
    }

    public void SetDoitVerser(bool doitVerser)
    {
        this.doitVerser = doitVerser;
    }
}