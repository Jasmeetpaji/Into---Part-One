using UnityEngine;
public class TrashInventory : MonoBehaviour
{
    [Header("Trash Inventory")]
    public bool isCarryingTrash = false;
    public bool HasTrash()
    {
        return isCarryingTrash;
    }
    public void PickUpTrash()
    {
        isCarryingTrash = true;
        Debug.Log("Trash picked up!");
    }
    public void ThrowAwayTrash()
    {
        isCarryingTrash = false;
        Debug.Log("Trash thrown away!");
    }
}