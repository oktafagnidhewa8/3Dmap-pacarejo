using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashLoader : MonoBehaviour
{
    [SerializeField] private float delay = 2f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private IEnumerator Start()
    {
        // tahan beberapa detik biar splash / logo kebaca
        yield return new WaitForSeconds(delay);

        // ganti scene ke menu berikutnya
        SceneManager.LoadScene(nextSceneName);
    }
}