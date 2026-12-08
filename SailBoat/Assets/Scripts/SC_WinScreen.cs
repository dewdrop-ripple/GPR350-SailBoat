using TMPro;
using UnityEngine;


// Made by Jordan

public class WinScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI mWinText;
    private Canvas mCanvas;


    private void Start() { mCanvas = GetComponent<Canvas>(); }

    public bool IsEnabled() { return mCanvas.enabled; }

    public void Enable() { if (!mCanvas.enabled) { mCanvas.enabled = true; } }

    public void SetText(string text) { mWinText.text = text; }
}
