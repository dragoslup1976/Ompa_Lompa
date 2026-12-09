using UnityEngine;
using UnityEngine.Video;

// Script de diagnostic : à poser sur n'importe quel objet de la scène.
// Écrit dans le Player.log (préfixe [DIAG]) l'état des VideoPlayer et des quads vidéo.
public class DiagVideo : MonoBehaviour
{
    void Start()
    {
        foreach (var vp in FindObjectsByType<VideoPlayer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string nom = vp.name;
            vp.errorReceived += (v, m) => Debug.LogError("[DIAG] " + nom + " erreur : " + m);
            vp.prepareCompleted += v => Debug.Log("[DIAG] " + nom + " prêt");
            Debug.Log("[DIAG] " + nom + " source=" + vp.source + " clip=" + (vp.clip ? vp.clip.name : "AUCUN")
                      + " mode=" + vp.renderMode + " actif=" + vp.gameObject.activeInHierarchy);
        }

        foreach (var r in FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (r.sharedMaterial == null || r.sharedMaterial.shader == null) continue;
            if (!r.sharedMaterial.shader.name.Contains("VideoWhiteKey")) continue;
            Debug.Log("[DIAG] " + r.name + " enabled=" + r.enabled + " actif=" + r.gameObject.activeInHierarchy
                      + " layer=" + LayerMask.LayerToName(r.gameObject.layer)
                      + " shaderOK=" + r.sharedMaterial.shader.isSupported
                      + " pos=" + r.transform.position);
        }

        Debug.Log("[DIAG] caméra=" + (Camera.main ? Camera.main.name + " cullingMask=" + Camera.main.cullingMask
                  + " display=" + Camera.main.targetDisplay : "AUCUNE"));
    }
}