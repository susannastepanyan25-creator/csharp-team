/*
Задача 1.1. Зарядка VR-контроллера.
Заряд контроллера растёт шагами по 25%, пока не достигнет 100%.
На каждом шаге вывести процент в консоль.
Когда заряд достиг 100% — покрасить индикатор в зелёный
и вывести "Controller ready!".
*/

using UnityEngine;

public class ControllerCharge : MonoBehaviour
{
    public Renderer indicator;
    public int charge = 0;

    void Start()
    {
        while (charge < 100)
        {
            charge += 25;
            Debug.Log("Charge: " + charge + "%");
        }

        indicator.material.color = Color.green;
        Debug.Log("Controller ready!");
    }
}
