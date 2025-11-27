using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para manejar escenas

public class Reiniciar : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
