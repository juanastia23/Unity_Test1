using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UIElements;

public class MaterialUpdated : MonoBehaviour
{
    public GameObject refernce;

    public string pivotName;
    void Update()
    {  
        Shader.SetGlobalVector(pivotName, refernce.transform.position); 
    }
}
