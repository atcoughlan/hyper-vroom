using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;

public class PetiteFilleDetector : MonoBehaviour, ITunnelingVignetteProvider
{
    private bool leftHandInside;
    private bool rightHandInside;

    public bool AreEyesCovered => leftHandInside && rightHandInside;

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
            Debug.Log("Left hand entered the box");
        }

        if (other.CompareTag("RightHand"))
        {
            rightHandInside = true;
            Debug.Log("Right hand entered the box");
        }

        if (AreEyesCovered)
        {
            Debug.Log("Both hands inside the ride");
            vignetteController.BeginTunnelingVignette(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("LeftHand"))
        {
            leftHandInside = false;
            Debug.Log("Left hand exited the box");
        }

        if (other.CompareTag("RightHand"))
        {
            rightHandInside = false;
            Debug.Log("Right hand exited the box");
        }

        if (!AreEyesCovered)
        {
            Debug.Log("Not enough hands inside the ride");
            vignetteController.EndTunnelingVignette(this);
        }
    }

    void Update()
    {
        
    }
}
