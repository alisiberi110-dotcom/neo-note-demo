using UnityEngine;

public class Diamond_IT : Item
{
    GameManager manager;


    private void Start()
    {
        manager = FindObjectOfType<GameManager>();
    }

    public override void LocalItemEvent()
    {
        manager.GetDiamond();
    }
}
