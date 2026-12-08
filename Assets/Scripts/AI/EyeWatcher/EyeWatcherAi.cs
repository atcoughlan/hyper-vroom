using NUnit.Framework.Internal.Filters;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;
using UnityEngine.Rendering;

public class EyeWatcherAi : MonoBehaviour
{
    [Header("Triggers")]
    [SerializeField] private List<RoomTrigger> triggers;

    [Header("Damage")]
    [SerializeField] private float minIntervalToOpenEye = 5;
    [SerializeField] private float maxIntervalToOpenEye = 10;
    [SerializeField] private float maxTimeOfDanger = 5;
    [SerializeField] private float maxDamageCooldown = 1;
    [SerializeField] private int sanityDamage = 10;

    [Header("Visuals")]
    [Header("Visuals/EyeLid")]
    [SerializeField] private Transform eyeLid;
    [SerializeField] private float fullyOpenAngle = 0;
    [SerializeField] private float fullyCloseAngle = 70;
    [Header("Visuals/Light")]
    [SerializeField] private Light attackLight;

    [Header("Sounds")]
    [SerializeField] private AudioSource warningSoundSource;

    bool _isAiActive = false;
    float _currentTimeOfDanger;
    float _currentIntervalOfDanger;
    float _currentStartIntervalOfDanger;
    float _damageCooldown = 0;

    private void Awake()
    {
        attackLight.enabled = false;
        RandomizeCurrentIntervalOfDanger();
        _currentTimeOfDanger = maxTimeOfDanger;
    }

    void Start()
    {
        foreach (var trigger in triggers)
        {
            trigger.OnRoomCrossing += Callback_OnRoomEnter;
        }
    }

    void Update()
    {
        if (_isAiActive)
        {
            _currentIntervalOfDanger -= Time.deltaTime;
            UpdateEyeVisuals(true);
            if (_currentIntervalOfDanger <= 0)
            {
                if (!attackLight.enabled)
                {
                    attackLight.enabled = true;
                }

                _currentTimeOfDanger -= Time.deltaTime;
                _damageCooldown -= Time.deltaTime;
                if (_currentTimeOfDanger > 0 && _damageCooldown <= 0)
                {
                    TryDamageSanity();
                    _damageCooldown = maxDamageCooldown;
                }
                else if (_currentTimeOfDanger <= 0)
                {
                    RandomizeCurrentIntervalOfDanger();
                    _currentTimeOfDanger = maxTimeOfDanger;
                    _damageCooldown = maxDamageCooldown;

                    if (attackLight.enabled)
                    {
                        attackLight.enabled = false;
                    }
                }
            }
        }
        else
        {
            UpdateEyeVisuals(false);

            if (attackLight.enabled)
            {
                attackLight.enabled = false;
            }
        }
    }

    void OnDestroy()
    {
        foreach (var trigger in triggers)
        {
            trigger.OnRoomCrossing -= Callback_OnRoomEnter;
        }
    }

    private void Callback_OnRoomEnter()
    {
        Debug.Log("EyeWatcherAi::Callback_OnRoomEnter called");
        if (!_isAiActive)
        {
            _isAiActive = true;
        }
        else
        {
            _isAiActive = false;
            RandomizeCurrentIntervalOfDanger();
            _currentTimeOfDanger = maxTimeOfDanger;
            _damageCooldown = maxDamageCooldown;
        }
    }

    private void UpdateEyeVisuals(bool isOpening)
    {
        RotateEyeLid(isOpening);

        HandleEyeWatcherSound();
    }

    private void TryDamageSanity()
    {
        MainCharacterFille.Instance?.DamageSanity(sanityDamage);
    }

    private void RotateEyeLid(bool isOpening)
    {
        if (isOpening)
        {
            if (_currentIntervalOfDanger < 0)
            {
                return;
            }

            float zAngle = Mathf.Lerp(fullyOpenAngle, fullyCloseAngle, _currentIntervalOfDanger / _currentStartIntervalOfDanger);
            eyeLid.transform.eulerAngles = new Vector3(0, 0, zAngle);
        }
        else
        {
            eyeLid.transform.eulerAngles = new Vector3(0, 0, fullyCloseAngle);
        }
    }

    private void HandleEyeWatcherSound()
    {
        if (_currentIntervalOfDanger < (_currentStartIntervalOfDanger / 2))
        {
            if (!warningSoundSource.isPlaying)
            {
                warningSoundSource.Play();
            }
        }
        else
        {
            if (warningSoundSource.isPlaying)
            {
                warningSoundSource.Stop();
            }
        }
    }

    void RandomizeCurrentIntervalOfDanger()
    {
        _currentIntervalOfDanger = Random.Range(minIntervalToOpenEye, maxIntervalToOpenEye);
        _currentStartIntervalOfDanger = _currentIntervalOfDanger;
    }
}
