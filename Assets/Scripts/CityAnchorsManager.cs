using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class CityAnchorsManager : MonoBehaviour
{
    [SerializeField] private RectTransform mapBackground;
    [SerializeField] private RectTransform markersParent;
    [SerializeField] private RectTransform buttonsParent;


    [ContextMenu("Normalize All City Markers")]
    public void NormalizeAllCityMarkers()
    {
        if (mapBackground == null || markersParent == null || buttonsParent == null)
        {
            Debug.LogError("Assign Map Background, Markers Parent and Buttons Parent.");
            return;
        }

        foreach (RectTransform parent in new[] { markersParent, buttonsParent })
        {
            foreach (RectTransform item in parent.GetComponentsInChildren<RectTransform>())
            {
                if (item == parent)
                    continue;

                Vector3 worldPosition = item.position;
                Vector3 localPosition = mapBackground.InverseTransformPoint(worldPosition);

                Rect rect = mapBackground.rect;

                float normalizedX = (localPosition.x - rect.xMin) / rect.width;
                float normalizedY = (localPosition.y - rect.yMin) / rect.height;

                item.anchorMin = new Vector2(normalizedX, normalizedY);
                item.anchorMax = new Vector2(normalizedX, normalizedY);
                item.anchoredPosition = Vector2.zero;
            }
        }

#if UNITY_EDITOR
        EditorUtility.SetDirty(gameObject.scene.IsValid() ? this : gameObject);
#endif

        Debug.Log("Map elements normalized.");
    }
}