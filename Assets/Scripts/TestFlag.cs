using UnityEngine;
using System;

public class TestFlag : MonoBehaviour, IInteractable
{

    public bool IsOpened {get; private set;}
    public string FlagID {get; private set;}
    public GameObject itemPrefab; //item that flag drops
    //  public Sprite openedSprite;     how the flag is going to look when opened
    void Start()
    {
        FlagID ??= GlobalHelper.GenerateUniqueID(gameObject);//UniqueID;
    }
    public bool CanInteract()
    {
        return !IsOpened;
    }
    public void Interact()
    {
        if(!CanInteract()) return;
        //OpenFlag
        OpenFlag();
    }
    private void OpenFlag()
    {
        //SetOpened
        SetOpened(true);

        //DropItem
        if (itemPrefab)
        {
            GameObject droppedItem=Instantiate(itemPrefab, transform.position+ Vector3.right, Quaternion.identity);
            
        }
    }

    public void SetOpened(bool opened)
    {
        if (IsOpened == opened)
        {
            //GetComponent<SpriteRenderer>().sprite=openedSprite;
            Console.WriteLine("openedSprite");
        }
    }
}
