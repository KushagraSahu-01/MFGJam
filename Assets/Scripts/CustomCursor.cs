
using UnityEngine;
using UnityEngine.EventSystems;

public class CustomCursor : MonoBehaviour
{
    [SerializeField] private Texture2D defaultCursor;
    [SerializeField] private Texture2D pointingCursor;

    [SerializeField] private Vector2 hotspot = Vector2.zero;

    private void Start()
    {
        Cursor.visible = true;
        Cursor.SetCursor(defaultCursor, hotspot, CursorMode.Auto);
    }

    private void Update()
    {
        if (EventSystem.current == null)
            return;

        bool hovering = EventSystem.current.IsPointerOverGameObject();

        Cursor.SetCursor(
            hovering ? pointingCursor : defaultCursor,
            hotspot,
            CursorMode.Auto
        );
    }

    private void OnDisable()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}
