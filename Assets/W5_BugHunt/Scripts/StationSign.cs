using UnityEngine;

// Not a station - this script only draws the station signs in the Game view.
// There are no bugs in here. You don't need to read it.
public class StationSign : MonoBehaviour
{
    [TextArea] public string text = "Station";

    void OnGUI()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        float k = Screen.height / 600f;
        Vector3 screen = cam.WorldToScreenPoint(transform.position);
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = Mathf.RoundToInt(13 * k);
        style.alignment = TextAnchor.MiddleCenter;
        style.wordWrap = true;

        float w = 170 * k;
        float h = 44 * k;
        GUI.Box(new Rect(screen.x - w / 2, Screen.height - screen.y - h / 2, w, h), text, style);
    }
}
