using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private RectTransform rect;
    private Vector2 nextPos;
    [SerializeField] private float centerPos;
    [SerializeField] private float leftPos;
    [SerializeField] private float speed;

    private bool atCenter;

    void Start()
    {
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
        Debug.Log("enter");
        if (rect.anchoredPosition != nextPos) return;

        atCenter = !atCenter; // à chaque toggle, change si atcenter est true ou false
        float xPos = atCenter ? centerPos : leftPos; //si atcenter (donc si true), center pos, sinon, leftpos
        nextPos = new Vector2(xPos, rect.anchoredPosition.y);
    }
}