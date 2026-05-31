using UnityEngine;
public class Head : MonoBehaviour {
    private void Start(){
        transform.localScale = new Vector3(1f, 1f, 1f);
        transform.localPosition = new Vector3(0f, 2.5f, 0f); //default radius of sphere is 0.5f
    }
}
