using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadScreen : MonoBehaviour
{
    [SerializeField] Slider loadBar;

    private void OnEnable()
    {
        loadBar.value = 0f;
    }

    private void UpdateSlider(float value)
    {
        value = Mathf.Clamp01(value);
        loadBar.value = value;
    }

    public IEnumerator FakeLoad()
    {
        float duration = 1f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            UpdateSlider(timer/duration);
            yield return null;
        }

        UpdateSlider(1f);
    }
}
