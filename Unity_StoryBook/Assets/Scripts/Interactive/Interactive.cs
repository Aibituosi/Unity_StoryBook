using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Interactive : MonoBehaviour
{
    public ItemName requireItem;

    public bool isDone;

    public void CheckItem(ItemName itemName)
    {
        if (itemName == requireItem && !isDone)
        {
          
            //使用这个物品 背包移除物品
            OnClickedAction();
           
            // EventHandler.CallItemUsedEvent(itemName);
        }
    }

    /// <summary>
    ///默认正确的物品的情况执行
    /// </summary>
    protected virtual void OnClickedAction()
    {
    }


    public virtual void EmptyClicked(string clickName)
    {
        Debug.Log("空点");
    }
}