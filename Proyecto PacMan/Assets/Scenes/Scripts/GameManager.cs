using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int frutas = 0;
    public int frutasNecesarias = 5;

    private bool jugadormuerto = false;
    private bool jugadorGano = false;  // << NUEVO

    [Header("UI")]
    public TMP_Text textoFrutas;
    public TMP_Text textoDerrota;
    public TMP_Text textoVictoria;

    [Header("Sonidos")]
    public AudioClip sonidoVictoria;
    public AudioClip sonidoDerrota;

    private AudioSource audioSource;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void Start()
    {
        Time.timeScale = 1f;

        textoFrutas.text = "Frutas Recogidas: 0";

        textoDerrota.gameObject.SetActive(false);
        textoVictoria.gameObject.SetActive(false);
    }

    private void Update()
    {
        // Si perdió → usar R
        if (jugadormuerto && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }

        // Si ganó → usar M para regresar al menú
        if (jugadorGano && Input.GetKeyDown(KeyCode.M))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene("menu");
        }
    }

    public void AgregarFruta()
    {
        frutas++;
        textoFrutas.text = "Frutas Recogidas: " + frutas;

        if (frutas >= frutasNecesarias)
            Ganar();
    }

    void Ganar()
    {
        jugadorGano = true;  // << ACTIVAR BANDERA

        textoFrutas.gameObject.SetActive(false);

        textoVictoria.gameObject.SetActive(true);
        textoVictoria.text = "¡Felicidades! Recolectaste todas las frutas\nPresiona M para volver al Menú";

        audioSource.PlayOneShot(sonidoVictoria);

        Time.timeScale = 0f;
    }

    public void Perder()
    {
        jugadormuerto = true;

        audioSource.PlayOneShot(sonidoDerrota);

        textoDerrota.gameObject.SetActive(true);
        textoDerrota.text = "¡Perdiste!\nPulsa R para Reiniciar";

        Time.timeScale = 0f;
    }
}
