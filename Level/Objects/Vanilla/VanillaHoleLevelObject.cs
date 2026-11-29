using System.Text.Json;
using UnityEngine;
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

public class VanillaHoleLevelObject : BaseLevelObject
{
    public static GameObject prefab;
    public static Sprite sprite;

    public VanillaHoleLevelObject(IntPtr ptr) : base(ptr) {}



    public override BaseSelectableObject.Abilities GetAbilities()
    {
        return BaseSelectableObject.Abilities.canMove | BaseSelectableObject.Abilities.canRotate | BaseSelectableObject.Abilities.canRect;
    }

    public override SerialLevelObject SerializeObject()
    {
        SerialLevelObject serialLevelObject = new SerialLevelObject("hole");

        serialLevelObject.data["pos"] = Vec3D.toJson(transform.position);
        serialLevelObject.data["size"] = Vec3D.toJson(new Vector3(transform.GetChild(5).localScale.x, transform.GetChild(4).localScale.x, transform.GetChild(4).localScale.y));
        serialLevelObject.data["rot"] = JsonSerializer.SerializeToElement(transform.eulerAngles.z);

        return serialLevelObject;
    }
}