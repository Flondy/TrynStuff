using UnityEngine;
using System.Collections;

public class arrayNULL : MonoBehaviour {

    ArrayList l;

	// Use this for initialization
	void Start () {
        l = new ArrayList();
	}
	
	// Update is called once per frame
	void Update () {
        Debug.Log(l);
        if(l == null ) {

            Debug.Log("l = null");
        }
        if (l.Count == 0)
        {

            Debug.Log("l = 0 Elements");
        }
	}
}
