using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class QuickTimeEvent : MonoBehaviour
{
    [Header("values")]
    [Tooltip("Rate the value drops by per second")]
    [SerializeField] private float valueDropRate = 5;

    [Tooltip("Amount that gets added to value per click")]
    [SerializeField] private float valueToAdd = 10;

    [Tooltip("Adds value in the beginning so you dont immidiately lose when the game starts")]
    [SerializeField] private float startValue = 10;

    [SerializeField] private float valueToHit = 100;


    [Header("visualisation")]
    [SerializeField] private GameObject UI;
    [SerializeField] private Image fillImage;

    [Header("Inputs")]
    //[SerializeField] private PlayableDirector winTimeLine;
    //[SerializeField] private PlayableDirector loseTimeLine;
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] private Animator animator;
    [SerializeField] private CinemachineCamera camera;


    private float QTEValue;
    public event Action onQTEWin;
    public event Action onQTELose;

    public void AddToQTEValue()
    {
        QTEValue += valueToAdd;
        animator.SetTrigger("isPounding");  
    }

    private void Update()
    {
        QTEValue -= valueDropRate * Time.deltaTime;
        QTEValue = Mathf.Clamp(QTEValue, 0, valueToHit);

        fillImage.fillAmount = QTEValue / valueToHit;
        //add wincondition below in if statement
        if (QTEValue >= 100)
        {
            Debug.Log("You won");
            onQTEWin?.Invoke();
            UI.SetActive(false);
            gameObject.SetActive(false);
        }
        else if (QTEValue == 0)
        {
            Debug.Log("you lose");
            onQTELose?.Invoke();
            UI.SetActive(false);
            gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        QTEValue += startValue;
        UI.SetActive(true);
        camera.gameObject.SetActive(true);

        inputHandler.isPlayerMoving = false;
        inputHandler.onInteract += AddToQTEValue;
    }

    private void OnDisable()
    {
        inputHandler.onInteract -= AddToQTEValue;
        camera.gameObject.SetActive(false);
        QTEValue = 0;
        inputHandler.isPlayerMoving = true;
    }
}
