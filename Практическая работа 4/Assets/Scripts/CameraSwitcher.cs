using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    // Публичные переменные для камер
    public Camera camera1;
    public Camera camera2;

    // Переменная для текущей камеры
    //private Camera currentCamera;

    void Start()
    {
        //Debug.Log("<color=red>Ошибка: </color>AssetBundle Start");
        // Установите камеру как активную
        camera1.gameObject.SetActive(true);
        camera2.gameObject.SetActive(false);

    }
    void Update()
    {
       //Debug.Log("<color=red>Ошибка: </color>AssetBundle Update");
       // Debug.Log(camera2.gameObject.activeSelf);

        if (Input.GetKeyDown(KeyCode.C))
            {
            camera1.gameObject.SetActive(!camera1.gameObject.activeSelf);
            camera2.gameObject.SetActive(!camera2.gameObject.activeSelf);
            //Debug.Log("<color=red>Ошибка: </color>AssetBundle if");
                
            }
    }

}