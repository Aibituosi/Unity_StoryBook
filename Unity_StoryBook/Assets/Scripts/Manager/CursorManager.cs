using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CursorManager : MonoBehaviour
{
    public RectTransform hand;

    public List<Sprite> handImgs;

    public bool isHandImg;

    // public InventoryManager inventoryManager;
    private Vector3 mouseWorldPos =>
        Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));

    [SerializeField] private ItemName currentItem;

    private bool canClick;

    private bool holdeItem;

    private void OnEnable()
    {
        EventHandler.ItemSelectedEvent += OnItemSelectedEvent;
        EventHandler.ItemUsedEvent += OnItemUsedEvent;
        EventHandler.BeforeSceneUnloadEvent += BeforeSceneUnloadEvent;
    }


    private void OnDisable()
    {
        EventHandler.ItemSelectedEvent -= OnItemSelectedEvent;
        EventHandler.ItemUsedEvent -= OnItemUsedEvent;
        EventHandler.BeforeSceneUnloadEvent -= BeforeSceneUnloadEvent;
    }


    private void Start()
    {
        currentItem = ItemName.None;
        if (isHandImg)
        {
            hand.gameObject.SetActive(true);
        }
        else
        {
            hand.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        canClick = ObjectAtMousePostion();

        if (hand.gameObject.activeInHierarchy)
            hand.position = Input.mousePosition;

        if (canClick && Input.GetMouseButtonDown(0) && !GameManager.Instance.isFadeAnimation)
        {
            //检测鼠标互动情况
            ClickAction(ObjectAtMousePostion().gameObject);
        }

        // if (Input.GetMouseButtonDown(1))
        // {
        //     OnItemSelectedEvent(ItemName.None, true);
        // }
    }

    private void BeforeSceneUnloadEvent()
    {
        // OnItemSelectedEvent(ItemName.None, true);
    }


    private void OnItemUsedEvent(ItemName obj)
    {
        currentItem = ItemName.None;
        holdeItem = false;
        hand.gameObject.SetActive(false);
    }

    private void OnItemSelectedEvent(ItemName itemName, bool isSelected)
    {
        holdeItem = isSelected;
        if (isSelected)
        {
            currentItem = itemName;
        }

        ChangeHandIcon(itemName);
        hand.gameObject.SetActive(holdeItem);
    }

    void ChangeHandIcon(ItemName itemName)
    {
        // hand.GetComponent<Image>().sprite
        switch (itemName)
        {
            case ItemName.None:
                hand.GetComponent<Image>().sprite = handImgs[0];
                break;
        }

        hand.GetComponent<Image>().SetNativeSize();
    }


    private void ClickAction(GameObject clickObject)
    {
        switch (clickObject.tag)
        {
            case "Teleport":
                var teleport = clickObject.GetComponent<Teleport>();
                teleport?.TelePortToScene();
                break;

            case "Interactive":
                var interactive = clickObject.GetComponent<Interactive>();

                interactive?.CheckItem(currentItem);

                break;
        }
    }


    /// <summary>
    /// 检测鼠标点击范围的碰撞体
    /// </summary>
    /// <returns></returns>
    Collider2D ObjectAtMousePostion()
    {
        return Physics2D.OverlapPoint(mouseWorldPos);
    }
}