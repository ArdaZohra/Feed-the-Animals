using UnityEngine;

using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour

{

public GameObject projectilePrefab;

public InputAction moveAction;

public InputAction fireAction;

public Vector2 moveInput;

public float playerSpeed;

public float xRange = 15;


void Start()

{

moveAction.Enable();

fireAction.Enable();

}




void Update()

{

moveInput = moveAction.ReadValue<Vector2>();

if(transform.position.x < - xRange)

{

transform.position = new Vector3(-xRange , transform.position.y, transform.position.z);

}

if(transform.position.x > xRange)

{

transform.position = new Vector3(xRange , transform.position.y, transform.position.z);

}



transform.Translate(Vector3.right * moveInput.x * Time.deltaTime * playerSpeed);


if(fireAction.triggered)

{

Instantiate(projectilePrefab, transform.position,projectilePrefab.transform.rotation);

}

}

} 