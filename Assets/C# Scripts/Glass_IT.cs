using UnityEngine;

public class Glass_IT : Item
{
    public float destTime;
    Collider coll;

    public override void LocalItemEvent()
    {
        //Destroy(gameObject, destTime);
    }

}
