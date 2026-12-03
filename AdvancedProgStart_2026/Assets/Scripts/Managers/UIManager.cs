using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    //Quick and Dirty Singleton pt2, the electric boogaloo
    public static UIManager Instance { get; private set; }

    [Tooltip("The textfield to update the pickup counter")]
    [SerializeField] TextMeshProUGUI pickupCounter;

    [Tooltip("The Slider to update the healthbar")]
    [SerializeField] Slider healthbar;
    private float value;

    [Tooltip("The textfield to update the speed counter")]
    [SerializeField] TextMeshProUGUI speedCounter;
    private float speed;

    //the amount of pickups already picked up
    private float pickupCounterValue = 0;

    private void Awake()
    {
        Instance = this;
        ResetHealth();
    }

    private void ResetHealth()
    {
        value = 1f;
        healthbar.value = value;
    }

    private void Start()
    {
        pickupCounter.text = pickupCounterValue.ToString();
    }

    private void Update()
    {
        UpdatePickupCounter();
        speedCounter.text = $"{speed} m/s";
    }

    /// <summary>
    /// updates the pickups and the textfield
    /// </summary>
    public void UpdatePickupCounter()
    {
        pickupCounterValue = StatManager.Instance.SpeedIncrements;
        pickupCounter.text = pickupCounterValue.ToString();
    }

    public IEnumerator UpdateHealth(float startHealth, float endHealth, float duration)
    {
        float currentHealth = startHealth;
        float time = 0f;

        while(time < duration)
        {
            time += Time.deltaTime;
            time = Mathf.Clamp(time, 0f, duration);

            currentHealth = Mathf.Lerp(startHealth, endHealth, time / duration);

            healthbar.value = currentHealth;

            yield return null;
        }
    }

    public void UpdateSpeed(float s)
    {
        speed = s;
    }
}
