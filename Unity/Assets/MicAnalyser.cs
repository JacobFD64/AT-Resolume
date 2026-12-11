using DynamicWeatherSystem;
using UnityEngine;

public class MicAnalyser : MonoBehaviour
{
    public AudioSource micSource;
    public WeatherManager weather;

    public WeatherStateData newWeather;

    public WeatherStateData clear;
    public WeatherStateData cloudy;
    public WeatherStateData rain;
    public WeatherStateData storm;

    public float rms;
    public float peak;

    public float smoothedRMS;

    public float transitionTime;


    public float smoothingSpeed = 3;

    public double cloudyThreshold = 0.03;
    public double rainThreshold = 0.05;
    public double stormThreshold = 0.07;


    private float[] samples = new float[1024];


    void Start()
    {
        micSource.clip = Microphone.Start(
            null, true, 10, AudioSettings.outputSampleRate
        );

        micSource.loop = true;

        // Wait for microphone recording to initialise
        StartCoroutine(StartMic());
    }

    System.Collections.IEnumerator StartMic()
    {
        while (Microphone.GetPosition(null) <= 0)
            yield return null;

        micSource.Play();
    }

    void Update()
    {
        CalculateRMS();

        smoothedRMS = Mathf.Lerp(smoothedRMS, rms, Time.deltaTime * smoothingSpeed);

        newWeather = DetermineWeather();

        if (newWeather != weather.CurrentState)
        {
            weather.SetWeather(newWeather, 5f);
        }
    }

    void CalculateRMS()
    {
        micSource.GetOutputData(samples, 0);

        float sum = 0f;
        peak = 0f;

        foreach (float sample in samples)
        {
            sum += sample * sample;
            peak = Mathf.Max(peak, Mathf.Abs(sample));
        }

        rms = Mathf.Sqrt(sum / samples.Length);
    }

    WeatherStateData DetermineWeather()
    {
        if (smoothedRMS >= stormThreshold)
            return storm;
        if (smoothedRMS >= rainThreshold)
            return rain;
        if (smoothedRMS >= cloudyThreshold)
            return cloudy;

        return clear;
    }
}
