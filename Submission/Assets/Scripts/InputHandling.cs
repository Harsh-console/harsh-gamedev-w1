using UnityEngine;
using UnityEngine.InputSystem;
public class InputHandling : MonoBehaviour{
    private PlayerControls controls;
    private Vector2 moveInput;
    public Player player;
    private InputAction _moveAction;
    private void Awake(){
        controls = new PlayerControls();
    }
    private void OnEnable(){
        controls.GamePlay.Enable();
        controls.GamePlay.Run.performed += StartRun;
    }
    private void OnDisable(){
        controls.GamePlay.Run.performed -= StartRun;
        controls.GamePlay.Disable();
    }
    private void Start(){
        _moveAction = controls.GamePlay.Move;
    }
    private void Update(){
        moveInput = _moveAction.ReadValue<Vector2>(); 
        //exit running as soon as wasd input is taken!
        if(moveInput.magnitude > 0.1f) {
            player.Walk(moveInput);
            player.isRunning = false;
        }
    }
    private void FixedUpdate(){
        
    }
    private void StartRun(InputAction.CallbackContext context){
        player.isRunning = (!player.isRunning);
    }
}
