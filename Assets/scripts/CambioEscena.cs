
using UnityEngine;
using UnityEngine.SceneManagement;

public class CambioEscena : MonoBehaviour
{
    public string nombreEscena = "lvl2";
    public GameObject canvas;

    void Start()
    {
        if (canvas != null) canvas.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<player>() != null)
        {
            canvas.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene(nombreEscena);
    }
}