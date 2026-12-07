using System;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.InputSystem;

public class ToggleLight : MonoBehaviour
{
    [SerializeField] private InputActionReference toggleAction;
    [SerializeField] private Light flashlight;
    [SerializeField] private AudioSource flashlightSound; 

    private void OnEnable()
    {
        toggleAction.action.performed += OnToggle; 
    }

    private void OnDisable()
    {
        toggleAction.action.performed += OnToggle;
    }

    private void OnToggle(InputAction.CallbackContext ctx)
    {
        flashlight.enabled = !flashlight.enabled;
        flashlightSound.Play(); 
    }
}
//Useless code, will just have it in here case of potential use