using UnityEngine;

public class MoveForward : MonoBehaviour
{

public float moveSpeed;

void Update()
{
    transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
}


}