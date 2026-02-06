using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public int meuValor = 1;


    void Update()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            meuValor = 2;
            Debug.Log("Apertou a tecla A. Novo valor: " + meuValor);
        }
    }
}