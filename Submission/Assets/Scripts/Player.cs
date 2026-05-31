using UnityEngine;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour {
    public CharacterController controller;
    public MainCamera mainCamera;
    public float mainCameraAngle_y; // in degrees
    public float playerAngle_y; // in degrees
    private Vector2 playerDir;
    public float speed = 3f;
    public float runningSpeed = 6f;
    public bool isRunning;
    public bool isGrounded;
    public int points;
    //use Awake instead of Start as it is called earlier
    private void Awake(){
    }
    private void Start(){
        points = 0;
        isGrounded = true;
        playerDir = Vector2.zero;
        playerAngle_y = 0;
        isRunning = false;
        controller = GetComponent<CharacterController>();
        Cursor.visible = true;
    }
    private void OnEnable(){
    }
    private void OnDisable(){
    }
    private void FixedUpdate(){
    }
    private void Update(){
        UpdatePlayerDirection();
        mainCameraAngle_y = mainCamera.transform.rotation.eulerAngles.y;
        if(isRunning) { 
            if(isGrounded) AutoRotate();
            Run();
            // as soon as wasd is pressed exit running!
        }
    }
    //Updates the direction of player in Game according to playerAngle_y : Rotate the whole player!
    private void UpdatePlayerDirection(){
        transform.localRotation = Quaternion.Euler(0, playerAngle_y, 0);
    }
    //Rotates the given (maybe unnormalized)  Vector by some Angle given in degree
    private Vector2 RotateVectorByAngle(Vector2 givenVector, float rotAngle){
        rotAngle *= Mathf.Deg2Rad;
        Vector2 newVector = new Vector2(givenVector.x * Mathf.Cos(rotAngle) - givenVector.y * Mathf.Sin(rotAngle), givenVector.x * Mathf.Sin(rotAngle) + givenVector.y * Mathf.Cos(rotAngle));
        return newVector;
    }
    //move with respect to mainCameraDir
    public void Walk(Vector2 moveInput){
        moveInput = moveInput.normalized;
        playerAngle_y = mainCameraAngle_y + 90 - Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;
        //moveInput = RotateVectorByAngle(moveInput, -mainCameraAngle_y).normalized;
        float realAngle_y = (90 - Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg) + mainCameraAngle_y - playerAngle_y;
        float realAngle = 90 - realAngle_y;
        Vector3 moveDirection = new Vector3(Mathf.Cos(realAngle * Mathf.Deg2Rad), 0, Mathf.Sin(realAngle * Mathf.Deg2Rad));
        Vector3 localMove = moveDirection  * speed * Time.deltaTime;
        Vector3 worldMove = transform.TransformDirection(localMove);
        controller.Move(worldMove);
    }
    //Assuming the playerAngle_y == mainCameraAngle_y;
    //playerAngle_y is used because when jumping, the running direction remains the playerAngle_y and we could change the mainCameraAngle_y
    public void Run(){
        //playerDir = new Vector3(Mathf.Cos(playerAngle_y * Mathf.Deg2Rad), 0, Mathf.Sin(playerAngle_y * Mathf.Deg2Rad));
        Vector3 moveDirection = new Vector3(0f, 0f, 1f);
        Vector3 localMove = moveDirection * runningSpeed * Time.deltaTime;
        Vector3 worldMove = transform.TransformDirection(localMove);
        controller.Move(worldMove);
    }
    //called when we start running and called at each frame when running!
    //makes the playerDir as mainCameraDir;
    public void AutoRotate(){
        playerAngle_y = mainCameraAngle_y;
    }
}
