using UnityEngine;

public class AudioListen : MonoBehaviour
{
    [SerializeField] AudioListener audioListener;
    [SerializeField] GameObject playerBody;

    private void Update()
    {
        audioListener.enabled = !playerBody.activeInHierarchy;
    }
}
