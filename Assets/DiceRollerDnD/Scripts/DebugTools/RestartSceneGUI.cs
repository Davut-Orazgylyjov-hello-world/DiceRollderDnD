using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiceRollerDnD.DebugTools
{
    public class RestartSceneGUI : MonoBehaviour
    {
        [SerializeField] private Rect buttonRect = new Rect(10, 10, 140, 40);

        private void OnGUI()
        {
            if (GUI.Button(buttonRect, "Restart Scene"))
            {
                RestartScene();
            }
        }

        private void RestartScene()
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }
    }
}