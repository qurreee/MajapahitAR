using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BackButtonHandler : MonoBehaviour
{
    private InputAction _backAction;

    void OnEnable()
    {
        _backAction = new InputAction(binding: "<Keyboard>/escape");
        _backAction.AddBinding("<Gamepad>/buttonEast"); // optional, jaga-jaga
        _backAction.performed += OnBackPressed;
        _backAction.Enable();
    }

    void OnDisable()
    {
        _backAction.performed -= OnBackPressed;
        _backAction.Disable();
        _backAction.Dispose();
    }

    private void OnBackPressed(InputAction.CallbackContext ctx)
    {
        SceneManager.LoadScene("MainMenuScene");
    }
}