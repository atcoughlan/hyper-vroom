using System;
using UnityEngine;
using UnityEngine.Events;

public class RoomTrigger : MonoBehaviour
{
    public Action OnRoomCrossing;
    bool _isDoubleEntering = false;

    void OnTriggerEnter(Collider other)
    {
        if (_isDoubleEntering)
        {
            return;
        }

        Debug.Log($"RoomTrigger::OnTriggerEnter called: {other.gameObject.name}");
        if (other.gameObject.TryGetComponent<PetiteFilleDetector>(out var _))
        {
            _isDoubleEntering = true;
            Debug.Log("RoomTrigger::OnTriggerEnter with MainCharacterFille !");
            OnRoomCrossing?.Invoke();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!_isDoubleEntering)
        {
            return;
        }

        Debug.Log($"RoomTrigger::OnTriggerExit called: {other.gameObject.name}");
        if (other.gameObject.TryGetComponent<PetiteFilleDetector>(out var _))
        {
            _isDoubleEntering = false;
            Debug.Log("RoomTrigger::OnTriggerExit with MainCharacterFille !");
        }
    }
}
