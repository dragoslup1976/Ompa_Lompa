using UnityEngine;

public class Flottaison : MonoBehaviour
{
    [Header("Réglages de la flottaison")]
    public float amplitude = 0.25f; // Hauteur du mouvement
    public float frequence = 1f;    // Vitesse du mouvement
    
    [Header("Rotation optionnelle")]
    public float vitesseRotation = 30f;

    private Vector3 positionDepart;

    void Start()
    {
        // Sauvegarde la position initiale de l'objet
        positionDepart = transform.position;
    }

    void Update()
    {
        // Calcul de la nouvelle position X grâce à la fonction Sinus
        float nouveauX = positionDepart.x + Mathf.Sin(Time.time * frequence * Mathf.PI * 2f) * amplitude;
        
        // Application de la nouvelle position
        transform.position = new Vector3(nouveauX, transform.position.y, transform.position.z);

        // Rotation lente sur lui-même (optionnel)
        transform.Rotate(Vector3.up, vitesseRotation * Time.deltaTime, Space.World);
    }
}
