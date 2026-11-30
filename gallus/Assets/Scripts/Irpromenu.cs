using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Irpromenu : MonoBehaviour
{

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("menu");
        }
    }

}
