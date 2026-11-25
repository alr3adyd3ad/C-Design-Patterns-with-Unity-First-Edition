using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class SceneController : MonoBehaviour
{
    public Button start;

    // Start is called before the first frame update
    void Start()
    {
        start.onClick.AddListener(GenericManager.Instance.StartGame);
    }
}
