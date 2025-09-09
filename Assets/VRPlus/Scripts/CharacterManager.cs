using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterManager : MonoBehaviour
{
    public CharacterController controller;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }
}
