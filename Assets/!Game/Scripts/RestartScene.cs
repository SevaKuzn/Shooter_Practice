using UnityEngine;
using UnityEngine.SceneManagement;
public class RestartScene : MonoBehaviour
{
    [SerializeField] private Player player;

    void Update()
    {
        if (player._health.IsDead)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
