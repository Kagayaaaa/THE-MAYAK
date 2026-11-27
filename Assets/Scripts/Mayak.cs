using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Mayak : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private Light lampLight;
    [SerializeField] private Button signalButton;
    [SerializeField] private Button stopButton;
    private Coroutine _signalCoroutine;
    private void Start()
    {
        if (lampLight != null)
            lampLight.enabled = false;

        if (signalButton != null)
            signalButton.onClick.AddListener(StartSignal);

        if (stopButton != null)
            stopButton.onClick.AddListener(StopSignal);
    }
    public void StartSignal()
    {
        if (_signalCoroutine != null)
            return;
        _signalCoroutine = StartCoroutine(SignalSequence());
    }
    public void StopSignal()
    {
        if (_signalCoroutine != null)
        {
            StopCoroutine(_signalCoroutine);
            _signalCoroutine = null;
        }
        lampLight.enabled = false;
    }

    private IEnumerator SignalSequence()
    {
        lampLight.enabled = true;
        yield return new WaitForSeconds(0.5f);

        lampLight.enabled = false;
        yield return new WaitForSeconds(0.5f);

        lampLight.enabled = true;
        yield return new WaitForSeconds(0.5f);

        lampLight.enabled = false;
        yield return new WaitForSeconds(0.5f);

        lampLight.enabled = true;
        yield return new WaitForSeconds(0.5f);
        
        lampLight.enabled = false;
        _signalCoroutine = null;
    }
}
