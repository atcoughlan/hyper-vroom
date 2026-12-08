using System;
using UnityEngine;
using UnityEngine.XR.OpenXR.NativeTypes;

public class MainCharacterFille : MonoBehaviour
{
    public static MainCharacterFille Instance;

    [SerializeField] private PetiteFilleDetector handsDetector;
    [SerializeField] private SanityComponent sanityComponent;

    private bool _immuneToDamage = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        handsDetector.OnEyeCoveredEvent += Callback_OnEyeCoveredEvent;
    }

    void OnDestroy()
    {
        Instance = null;
        handsDetector.OnEyeCoveredEvent -= Callback_OnEyeCoveredEvent;
    }

    public void DamageSanity(int damage)
    {
        if (_immuneToDamage)
        {
            Debug.Log($"Main character is currently immune to damage: {damage}");
            return;
        }

        Debug.Log($"Main character received {damage} damage");
        sanityComponent.DamageSanity(damage);
    }

    private void Callback_OnEyeCoveredEvent(bool areCovered)
    {
        _immuneToDamage = areCovered;
    }
}
