using System;
using NaughtyAttributes;
using UnityEngine;

public class HandsView : MonoBehaviour
{
    [BoxGroup("References"), SerializeField] private Transform _content;

    private Vector3 _axis;

    private void Update()
    {
        Quaternion rotation = Quaternion.Euler(_axis);
        
        _content.localRotation = Quaternion.Lerp(_content.localRotation, rotation, 5f * Time.deltaTime);
        
        _axis = Vector3.Lerp(_axis, Vector3.zero, 15f * Time.deltaTime);
    }

    public void Look(Vector3 axis)
    {
        _axis += -axis;
    }
}