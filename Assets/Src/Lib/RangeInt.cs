using UnityEditor;
using UnityEngine;
using System;

[Serializable]
public class RangeInt {

  public int lo;
  public int hi;

  public RangeInt(int lo, int hi) {
    Util.Require(lo <= hi, "lo has to be <= than hi");

    this.lo = lo;
    this.hi = hi;
  }
}

#if UNITY_EDITOR

// Custom drawer for RangeInt
[CustomPropertyDrawer(typeof(RangeInt))]
public class RangeIntDrawer : PropertyDrawer {

  public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
    EditorGUI.BeginProperty(position, label, property);

    position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

    EditorGUI.indentLevel = 0;

    float labelWidth = 30f;
    float halfWidth = (position.width - labelWidth) * 0.5f;

    SerializedProperty loProp = property.FindPropertyRelative("lo");
    SerializedProperty hiProp = property.FindPropertyRelative("hi");

    EditorGUI.LabelField(new Rect(position.x, position.y, labelWidth, position.height), "Lo");
    EditorGUI.PropertyField(
      new Rect(position.x + labelWidth, position.y, halfWidth - labelWidth, position.height),
      loProp,
      GUIContent.none
    );

    EditorGUI.LabelField(new Rect(position.x + halfWidth, position.y, labelWidth, position.height), "Hi");
    EditorGUI.PropertyField(
      new Rect(position.x + halfWidth + labelWidth, position.y, halfWidth - labelWidth, position.height),
      hiProp,
      GUIContent.none
    );

    EditorGUI.EndProperty();
  }

  public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
    return base.GetPropertyHeight(property, label);
  }
}

#endif