using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadMapButton : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "Map_Pacarejo";

    public void LoadSelectedMap()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}