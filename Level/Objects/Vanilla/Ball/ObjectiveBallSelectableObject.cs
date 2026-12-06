using Il2Cpp;
using MelonLoader;

public class ObjectiveBallSelectableObject : BaseSelectableObject
{
    public ObjectiveBallSelectableObject(IntPtr ptr) : base(ptr) {}

    public ObjectiveBall objectiveBall;

    public override BaseSelectableObject.Abilities GetAbilities()
    {
        return BaseSelectableObject.Abilities.canMove;
    }

    void Awake()
    {
        objectiveBall = GetComponent<ObjectiveBall>();
    }

    public override void OnEditorUpdate()
    {
        if (GameManager.Instance.IsStarted)
            return;

        objectiveBall.Awake();
    }

}
