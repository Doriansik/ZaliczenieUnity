using UnityEngine;


[CreateAssetMenu(fileName = "PackageTypeSO", menuName = "ScriptableObject/PackageTypeSO")]
public class PackageTypeSO : ScriptableObject
{
    public PackageType packageType;
    public Sprite[] sprites;
}

public enum PackageType
{
    Item,
    Food,
    Plant
}
