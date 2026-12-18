using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private RectTransform rect;
    private Vector2 nextPos;
    [SerializeField] private float centerPos;
    [SerializeField] private float leftPos;
    [SerializeField] private float speed;

    public GameObject axiomPage;
    public GameObject agramPage;
    private MovePage axioPanelMoving;
    private MovePage potPanelMoving;

    private bool atCenter;

    void Start()
    {
        axioPanelMoving = axiomPage.GetComponent<MovePage>();
        potPanelMoving = agramPage.GetComponent<MovePage>();
        rect = GetComponent<RectTransform>();
        nextPos = rect.anchoredPosition;
    }

    void Update()
    {
        rect.anchoredPosition = Vector2.MoveTowards(
        rect.anchoredPosition, nextPos, speed);
    }

    public void ToggleUI()
    {
        if (!axioPanelMoving.isDragged || !potPanelMoving)
        {
            Debug.Log("enter");
            if (rect.anchoredPosition != nextPos) return;

            atCenter = !atCenter; // à chaque toggle, change si atcenter est true ou false
            float xPos = atCenter ? centerPos : leftPos; //si atcenter (donc si true), center pos, sinon, leftpos
            nextPos = new Vector2(xPos, rect.anchoredPosition.y);
        }
        else
        {
            Debug.Log("is being dragged, locked from other");
        }
 
    }
}