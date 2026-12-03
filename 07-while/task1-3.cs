/*
Задача 1.3. Подсказка хотя бы один раз.
Показать панель-подсказку и увеличить счётчик показов.
Повторять, пока счётчик показов меньше 1.
После цикла скрыть панель и вывести "Hint closed".
*/

using UnityEngine;

public class HintOnce : MonoBehaviour
{
    public GameObject hintPanel;
    public int shows = 0;

    void Start()
    {
        do
        {
            shows++;
            hintPanel.SetActive(true);
            Debug.Log("Hint shown: " + shows);
        }
        while (shows < 1);

        hintPanel.SetActive(false);
        Debug.Log("Hint closed");
    }
}
