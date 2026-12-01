using System.Collections;
using UnityEngine;

public class QuickTimeEvent : MonoBehaviour
{
    [SerializeField] private float valueToGoDown = 5;
    [SerializeField] private float timeToGoDown = 0.5f;
    [SerializeField] private float valueToGoUp = 10;
    [SerializeField] private float QTEValue;

    public void AddToQTEValue()
    {
        QTEValue += valueToGoUp;
    }

    private void Update()
    {
        float currentTimeToHit = Time.time + timeToGoDown;

        //add wincondition below in if statement
        if (QTEValue >= 100)
        {
            Debug.Log("You won");
            this.gameObject.SetActive(false);
        }
        if (Time.time >= currentTimeToHit)
        {
            QTEValue -= valueToGoDown;
            currentTimeToHit = Time.time + timeToGoDown;
        }

        Debug.Log(QTEValue);
    }
}
