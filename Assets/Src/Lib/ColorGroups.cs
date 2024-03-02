using UnityEngine;
using System.Collections.Generic;

public enum ColorGroup
{
  Blue,
  Green,
  Red,
  Yellow
}

public static class ColorGroups
{
  private static readonly Dictionary<ColorGroup, Color> colorMaping = new Dictionary<ColorGroup, Color>
  {
    [ColorGroup.Blue] = new Color32(15, 78, 252, 255),
    [ColorGroup.Green] = new Color32(2, 189, 33, 255),
    [ColorGroup.Red] = new Color32(242, 24, 53, 255),
    [ColorGroup.Yellow] = new Color32(252, 186, 3, 255)
  };

  public static Color GetColor(ColorGroup colorGroup)
  {
    return colorMaping[colorGroup];
  }
}