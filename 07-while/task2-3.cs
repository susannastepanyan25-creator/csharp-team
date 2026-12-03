/*
Задача 2.3. Уровни детализации объекта (LOD).
Есть массив из трёх объектов LOD.
По числу lod (0–2) через switch expression получить название уровня
(High detail, Medium detail, Low detail, иначе Unknown).
В цикле for по массиву включить только объект с индексом lod,
остальные выключить, и вывести для каждого название и ON/OFF.
*/

using UnityEngine;

public class LodSwitcher : MonoBehaviour
{
    public GameObject[] lodLevels;
    public int lod = 2;

    void Start()
    {
        for (int i = 0; i < lodLevels.Length; i++)
        {
            string title = i switch
            {
                0 =>"High detail",
                1 => "Medium detail",
                2 => "Low detail",
                _ => "Unknown"
            };

            bool active = (i == lod);
            lodLevels[i].SetActive(active);
            Debug.Log(title + ": " + (active ? "ON" : "OFF"));
        }
    }
}
