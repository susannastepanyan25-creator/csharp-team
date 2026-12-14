using UnityEngine;

namespace Methods
{
    public class Task5_SumCost : MonoBehaviour
    {
        public int[] lodCosts = { 100, 50, 20 };

        void Start()
        {
            Debug.Log("Total cost: " + SumCost(100, 50, 20));

            Debug.Log("LOD costs: " + SumCost(lodCosts));
        }

        int SumCost(params int[] costs)
        {
            int sum = 0;

            foreach (int cost in costs)
            {
                sum += cost;
            }

            return sum;
        }
    }
}