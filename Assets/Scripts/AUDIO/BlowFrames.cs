using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Video;

namespace OmpaLompa.Audio
{
    /// <summary>
    /// Pilote directement le mp4 du souffle (sans PNG).
    /// À placer sur le quad Anim_Blow, à côté du VideoPlayer.
    /// progression = 0 -> début du clip, progression = 1 -> fin.
    /// </summary>
    [RequireComponent(typeof(VideoPlayer))]
    public class AnimationSouffle : MonoBehaviour
    {
        public enum ALArret
        {
            Revient,   // le mouvement repart en arrière jusqu'au début
            Reste,     // se fige là où il est arrivé
            Finit      // continue tout seul jusqu'à la fin
        }

        [Header("Activation")]
        [Tooltip("Les souffles plus faibles que cette valeur sont ignorés.")]
        [FormerlySerializedAs("intensitateMinima")]
        [SerializeField, Range(0f, 0.9f)] float intensiteMinimale = 0.1f;
        [Tooltip("Durée de souffle nécessaire avant que le mouvement démarre (secondes).")]
        [FormerlySerializedAs("secundePanaPorneste")]
        [SerializeField, Min(0f)] float secondesAvantDemarrage = 0.3f;

        [Header("Durée du mouvement complet")]
        [Tooltip("Secondes du début à la fin avec un souffle FAIBLE.")]
        [FormerlySerializedAs("secundeSufluSlab")]
        [SerializeField, Min(0.1f)] float secondesSouffleFaible = 4f;
        [Tooltip("Secondes du début à la fin avec un souffle FORT.")]
        [FormerlySerializedAs("secundeSufluTare")]
        [SerializeField, Min(0.1f)] float secondesSouffleFort = 1.5f;

        [Header("Quand on arrête de souffler")]
        [FormerlySerializedAs("laOprire")]
        [SerializeField] ALArret aLArret = ALArret.Revient;
        [Tooltip("Secondes pour revenir de la fin au début (seulement pour Revient).")]
        [FormerlySerializedAs("secundeRevenire")]
        [SerializeField, Min(0.1f)] float secondesRetour = 1.5f;

        [Header("Suivi en mode Play (lecture seule)")]
        [SerializeField, Range(0f, 1f)] float progression;

        VideoPlayer vp;
        float dureeSouffle;
        float vitesse = 1f;
        bool recherche;          // vrai pendant que la vidéo saute à un autre instant
        float momentRecherche;

        /// <summary>vrai = l'animation a fini, le personnage peut reprendre la marche.</summary>
        public bool EstTermine { get; private set; }

        // On s'arrête 2 images avant la fin, pour que la vidéo ne s'arrête pas toute seule
        double Fin
        {
            get
            {
                double fps = vp.frameRate > 0 ? vp.frameRate : 30;
                return System.Math.Max(0.1, vp.length - 2.0 / fps);
            }
        }

        void Awake()
        {
            vp = GetComponent<VideoPlayer>();
            vp.playOnAwake = false;
            vp.isLooping = false;
            vp.skipOnDrop = true;
            vp.seekCompleted += QuandRechercheTerminee;
            vp.loopPointReached += QuandClipTermine;
            vp.Prepare();
        }

        void OnDestroy()
        {
            if (vp == null) return;
            vp.seekCompleted -= QuandRechercheTerminee;
            vp.loopPointReached -= QuandClipTermine;
        }

        void QuandRechercheTerminee(VideoPlayer source) => recherche = false;

        void QuandClipTermine(VideoPlayer source) => progression = 1f;

        /// <summary>Repart du début.</summary>
        public void Redemarrer()
        {
            if (vp == null) vp = GetComponent<VideoPlayer>();
            progression = 0f;
            dureeSouffle = 0f;
            EstTermine = false;
            vp.Play();
            vp.Pause();
            AllerA(0f);
        }

        /// <summary>Appelée à chaque image tant que la réaction de souffle est active.</summary>
        public void Actualiser(bool souffle, float intensite)
        {
            if (!vp.isPrepared) return;
            if (recherche && Time.unscaledTime - momentRecherche > 0.5f) recherche = false; // sécurité

            if (souffle && intensite >= intensiteMinimale)
            {
                EstTermine = false;
                dureeSouffle = Mathf.Min(secondesAvantDemarrage, dureeSouffle + Time.deltaTime);

                if (dureeSouffle >= secondesAvantDemarrage)
                {
                    // 0 = souffle faible, 1 = souffle fort
                    float t = Mathf.InverseLerp(intensiteMinimale, 1f, intensite);
                    Avancer(Mathf.Lerp(secondesSouffleFaible, secondesSouffleFort, t));
                }
                else vp.Pause();
            }
            else
            {
                dureeSouffle = Mathf.Max(0f, dureeSouffle - Time.deltaTime);

                if (progression <= 0.001f)
                {
                    vp.Pause();
                    EstTermine = true;   // souffle trop court, ou déjà revenu au début
                }
                else if (aLArret == ALArret.Revient) Reculer();
                else if (aLArret == ALArret.Finit)
                {
                    if (progression >= 1f) EstTermine = true;
                    else Avancer(secondesSouffleFort);
                }
                else vp.Pause();     // Reste
            }
        }

        // Lit la vidéo en avant, pour que tout le clip dure 'secondes'
        void Avancer(float secondes)
        {
            if (recherche) return;
            if (progression >= 1f) { vp.Pause(); return; }

            vitesse = Mathf.Clamp((float)(Fin / secondes), 0.05f, 10f);
            vp.playbackSpeed = vitesse;
            if (!vp.isPlaying) { vp.Play(); return; }

            progression = Mathf.Clamp01((float)(vp.time / Fin));
            if (progression >= 1f) vp.Pause();
        }

        // VideoPlayer ne sait pas lire à l'envers : on recule petit à petit
        void Reculer()
        {
            vp.Pause();
            progression = Mathf.Max(0f, progression - Time.deltaTime / secondesRetour);
            if (!recherche) AllerA(progression);
        }

        void AllerA(float p)
        {
            if (!vp.isPrepared) return;
            recherche = true;
            momentRecherche = Time.unscaledTime;
            vp.time = p * Fin;
        }

        // Après Update, pour que BambouCreature n'écrase pas notre vitesse
        void LateUpdate()
        {
            if (vp.isPlaying) vp.playbackSpeed = vitesse;
        }
    }
}
