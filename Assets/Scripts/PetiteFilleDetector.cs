using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;

public class PetiteFilleDetector : MonoBehaviour, ITunnelingVignetteProvider
{
    private bool leftHandInside;
    private bool rightHandInside;

    public bool AreEyesCovered => leftHandInside && rightHandInside;
    public Action<bool> OnEyeCoveredEvent;

    [SerializeField]
    private TunnelingVignetteController vignetteController;

    [SerializeField]
    private VignetteParameters customParameters;

    public VignetteParameters vignetteParameters => customParameters;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("LeftHand"))
        {
            leftHandInside = true;
        }

        if (other.CompareTag("RightHand"))
        {
            rightHandInside = true;
        }

        if (AreEyesCovered)
        {
            vignetteController.BeginTunnelingVignette(this);
            OnEyeCoveredEvent?.Invoke(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("LeftHand"))
        {
            leftHandInside = false;
        }

        if (other.CompareTag("RightHand"))
        {
            rightHandInside = false;
        }

        if (!AreEyesCovered)
        {
            vignetteController.EndTunnelingVignette(this);
            OnEyeCoveredEvent?.Invoke(false);
        }
    }
}
