using UnityEngine;

public class DataSet : MonoBehaviour
{


    private void Start()
    {
  
    }

    // Update is called once per frame
    void Update()
    {
       
       Shader.SetGlobalVector("_RevelPosition",transform.position);
       
    }
}
