using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public sealed class SpritePreviewAttribute : PropertyAttribute
{
    public const int DefaultHeight = 64;

    public readonly int Height;

    public SpritePreviewAttribute()
    {
        Height = DefaultHeight;
    }

    public SpritePreviewAttribute(int height)
    {
        Height = height;
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(SpritePreviewAttribute))]
public class SpritePreviewPropertyDrawer : PropertyDrawer
{
    private static readonly Dictionary<string, Type> s_MappedPropertyTypeToSystemType =
        new Dictionary<string, Type>()
        {
            { "PPtr<$Sprite>", typeof(Sprite) },
            { "PPtr<$Texture>", typeof(Texture) },
            { "PPtr<$Texture2D>", typeof(Texture2D) },
        };

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        bool isObject = property.propertyType == SerializedPropertyType.ObjectReference;

        if (!isObject)
        {
            return base.GetPropertyHeight(property, label);
        }

        if (property.objectReferenceValue == null)
        {
            return base.GetPropertyHeight(property, label);
        }

        var targetAttribute = (SpritePreviewAttribute)attribute;

        return EditorGUIUtility.singleLineHeight + targetAttribute.Height;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        bool isObject = property.propertyType == SerializedPropertyType.ObjectReference;

        if (!isObject)
        {
            label = EditorGUI.BeginProperty(position, label, property);

            var contentRect = EditorGUI.PrefixLabel(position, label);

            EditorGUI.LabelField(position, "");
            EditorGUI.HelpBox(contentRect, "Property should be an object", MessageType.Warning);

            EditorGUI.EndProperty();

            return;
        }

        bool supportedType = s_MappedPropertyTypeToSystemType.ContainsKey(property.type);

        if (!supportedType)
        {
            label = EditorGUI.BeginProperty(position, label, property);

            var contentRect = EditorGUI.PrefixLabel(position, label);

            EditorGUI.LabelField(position, "");
            EditorGUI.HelpBox(contentRect, "Type is not suppored", MessageType.Warning);

            EditorGUI.EndProperty();

            return;
        }

        DrawProperty(position, property, label);
    }

    private void DrawProperty(Rect position, SerializedProperty property, GUIContent label)
    {
        label = EditorGUI.BeginProperty(position, label, property);

        var contentRect = EditorGUI.PrefixLabel(position, label);
        contentRect.height = EditorGUIUtility.singleLineHeight;

        var objectType = s_MappedPropertyTypeToSystemType[property.type];

        property.objectReferenceValue = EditorGUI.ObjectField(
            contentRect,
            property.objectReferenceValue,
            objectType,
            false
        );

        if (property.objectReferenceValue != null)
        {
            var targetAttribute = (SpritePreviewAttribute)attribute;
            contentRect.height = targetAttribute.Height;
            contentRect.width = GetPropertyWidth(property);
            contentRect.y += EditorGUIUtility.singleLineHeight;

            Texture texture = null;
            if (property.objectReferenceValue is Sprite sprite)
            {
                texture = sprite.texture;
            }
            else if (property.objectReferenceValue is Texture textureValue)
            {
                texture = textureValue;
            }

            if (texture != null)
            {
                GUI.DrawTexture(contentRect, texture);
            }
        }

        EditorGUI.EndProperty();
    }

    private float GetPropertyWidth(SerializedProperty property)
    {
        var targetAttribute = (SpritePreviewAttribute)attribute;

        if (property.objectReferenceValue is Sprite sprite)
        {
            var aspect = sprite.textureRect.width / sprite.textureRect.height;
            var width = aspect * targetAttribute.Height;
            return width;
        }

        if (property.objectReferenceValue is Texture texture)
        {
            var aspect = (float)texture.width / texture.height;
            var width = aspect * targetAttribute.Height;
            return width;
        }

        if (property.objectReferenceValue is Texture2D texture2d)
        {
            var aspect = (float)texture2d.width / texture2d.height;
            var width = aspect * targetAttribute.Height;
            return width;
        }

        return 0;
    }
}
#endif
