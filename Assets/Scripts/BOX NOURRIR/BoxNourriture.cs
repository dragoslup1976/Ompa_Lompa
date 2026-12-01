using UnityEngine;


/// Si la boîte est inclinée au-delà de pourAngle,
/// les particules démarrent ; sinon elles s'arrêtent.
/// Le script ne modifie jamais la rotation de la boîte, il la lit seulement.

public class BoxNourriture : MonoBehaviour
{
    [Tooltip("Ton système de particules. Désactive 'Play On Awake' dessus")]
    public ParticleSystem particules;

    bool enCours;

    bool doitVerser = false;  

    void Update()
    {
       
        if (doitVerser == enCours) return;
        enCours = doitVerser;

        if (particules == null) return;

        if (enCours) particules.Play();
        else particules.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    public void SetDoitVerser(bool doitVerser)
    {
        this.doitVerser = doitVerser;
    }
}