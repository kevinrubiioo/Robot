using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InicioButton : MonoBehaviour
{
    public void InicioGame()
    {
      SceneManager.LoadScene("Inicio");
    }
}
