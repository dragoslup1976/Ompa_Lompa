using UnityEngine;
using UnityEngine.Video;

namespace OmpaLompa.Audio
{
    /// <summary>
    /// Un souffle déclenche le mp4, qui est lu UNE fois jusqu'à la fin.
    /// À placer sur le quad Anim_Blow, à côté du VideoPlayer.
    /// </summary>
    [RequireComponent(typeof(VideoPlayer))]
    public class AnimationSouffle : MonoBehaviour
    {
        [Tooltip("Vitesse de lecture (1 = normale, 2 = deux fois plus vite).")]
        [SerializeField, Range(0.1f, 4f)] float vitesse = 1f;

        VideoPlayer vp;
        float tempsEcoule;

        /// <summary>vrai = le clip est arrivé à la fin.</summary>
        public bool EstTermine { get; private set; }

        float momentFin = -1f;

        /// <summary>Secondes écoulées depuis la fin du clip (0 tant qu'il n'est pas fini).</summary>
        public float SecondesDepuisLaFin => EstTermine && momentFin >= 0f ? Time.time - momentFin : 0f;

        void Awake()
        {
            vp = GetComponent<VideoPlayer>();
            vp.playOnAwake = false;
            vp.isLooping = false;
            vp.loopPointReached += QuandClipTermine;
            vp.Prepare();
        }

        void OnDestroy()
        {
            if (vp != null) vp.loopPointReached -= QuandClipTermine;
        }

        void QuandClipTermine(VideoPlayer source) => Terminer();

        void Terminer()
        {
            if (EstTermine) return;
            EstTermine = true;
            momentFin = Time.time;
        }

        /// <summary>Lance le clip depuis le début.</summary>
        public void Redemarrer()
        {
            if (vp == null) vp = GetComponent<VideoPlayer>();
            EstTermine = false;
            momentFin = -1f;
            tempsEcoule = 0f;
            vp.time = 0;
            vp.playbackSpeed = vitesse;
            vp.Play();
        }

        /// <summary>Appelée à chaque image : le souffle ne change plus rien après le déclenchement.</summary>
        public void Actualiser(bool souffle, float intensite)
        {
            if (EstTermine || !vp.isPrepared) return;

            // Sécurité : si Unity ne signale pas la fin, on termine après la durée du clip + 1 s
            tempsEcoule += Time.deltaTime;
            if (tempsEcoule > vp.length / vitesse + 1.0) Terminer();
        }

        // Après Update, pour que BambouCreature n'écrase pas notre vitesse
        void LateUpdate()
        {
            if (vp.isPlaying) vp.playbackSpeed = vitesse;
        }
    }
}