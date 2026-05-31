using UnityEngine;
public class Body : MonoBehaviour {
    private void Start(){
        transform.localScale = new Vector3(2f, 2f, 2f);
        transform.position = new Vector3(0f, 1f, 0f);
    }
}
