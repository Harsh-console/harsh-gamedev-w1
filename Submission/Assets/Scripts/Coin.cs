using UnityEngine;
public class Coin : MonoBehaviour {
    private float rotationSpeed;
    private float rotAngle = 0f;
    private void Start(){
        rotationSpeed = 100f;
    }
    private void FixedUpdate(){
        rotAngle += rotationSpeed * Time.fixedDeltaTime;
        if(rotAngle > 360) rotAngle -= 360;
        transform.localRotation = Quaternion.Euler(rotAngle, rotAngle, rotAngle);
    }
    private void OnCollisionEnter(Collision collision){
        //Player player = collision.gameObject.GetComponent<Player>();
        //player.points++;
        Debug.Log("Collision!");
        //transform.Translate(new Vector3(-50, -50, -50));
    }
}
