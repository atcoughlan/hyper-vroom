using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;

public class DamageVignetteProvider : MonoBehaviour, ITunnelingVignetteProvider
{
    [SerializeField] private TunnelingVignetteController vignetteController;
    [SerializeField] private VignetteParameters damageParameters;
    [SerializeField] float vignetteDuration = 0.3f;

    private Coroutine damageCoroutine;

    public void TriggerDamageVignette()
    {
        if (damageCoroutine != null)
        {
            StopCoroutine(damageCoroutine);
        }

        damageCoroutine = StartCoroutine(DamageVignetteCoroutine());
    }

    private IEnumerator DamageVignetteCoroutine()
    {
        vignetteController.BeginTunnelingVignette(this);

        yield return new WaitForSeconds(vignetteDuration);

        vignetteController.EndTunnelingVignette(this);

        damageCoroutine = null;
    }

    public VignetteParameters vignetteParameters => damageParameters;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
