using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TileConfig", menuName = "Game/TileConfig")]
public class TileConfig : ScriptableObject
{
    // Danh sách 14 Icon (sprite) cho các ô gạch
    public List<Sprite> tileIcons; 
    
    // Sprite cho nền của ô gạch (tile-base.png)
    public Sprite tileBase; 
}