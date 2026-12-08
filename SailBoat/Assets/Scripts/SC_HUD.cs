using TMPro;
using UnityEngine;


// Made by Jordan

public class HUD : MonoBehaviour
{
    [SerializeField] private Boat mBoat;

    [SerializeField] private GameObject mWindIndicator;
    [SerializeField] private TextMeshProUGUI mWindSpeedText;
    [SerializeField] private TextMeshProUGUI mTimeText;

    private WindManager mWindManager;


    private void Start()
    {
        mWindManager = FindAnyObjectByType<WindManager>();
    }

    private void Update()
    {
        Vector3 forward = mBoat.GetForwardVector();
        forward.y = 0f;
        float windAngle = Vector3.SignedAngle(forward, mWindManager.GetWind(), Vector3.up);
        mWindIndicator.transform.localRotation = Quaternion.Euler(0, 0, -windAngle);

        float windSpeed = Mathf.FloorToInt(mBoat.GetLinearVelocity().magnitude * 4) / 4;
        mWindSpeedText.text = windSpeed.ToString() + " m/s";

        int seconds = Mathf.FloorToInt(mBoat.GetElapsedTime());
        int minutes = (int) (seconds / 60);
        seconds -= minutes * 60;

        string sec = seconds.ToString();
        if (seconds < 10) sec = "0" + sec;
        string min = minutes.ToString();
        if (minutes < 10) min = "0" + min;

        mTimeText.text = min + ":" + sec;
    }
}
