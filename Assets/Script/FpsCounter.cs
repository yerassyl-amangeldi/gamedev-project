using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    private float fps;
    private float timer;
    private int frames;
    private GUIStyle style;

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    private void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;

        if (timer >= 0.5f)
        {
            fps = frames / timer;
            frames = 0;
            timer = 0f;
        }
    }

    private void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 32;
            style.alignment = TextAnchor.UpperCenter;
            style.normal.textColor = Color.green;
        }

        GUI.Label(new Rect(Screen.width / 2f - 150f, 10f, 300f, 50f), "FPS: " + Mathf.RoundToInt(fps), style);
    }
}
