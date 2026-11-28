public class Note_IT : Item
{
    GameManager manager;
    public int index;

    private void Start()
    {
        manager = FindObjectOfType<GameManager>();
    }

    public override void LocalItemEvent()
    {
        manager.GiveNote(index);
    }
}