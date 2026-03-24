using UnityEngine;

namespace StrikeFront.Gameplay
{
    [CreateAssetMenu(menuName = "Strike Front/Level Catalog", fileName = "LevelCatalog")]
    public class LevelCatalog : ScriptableObject
    {
        public LevelData[] levels = System.Array.Empty<LevelData>();
    }
}
