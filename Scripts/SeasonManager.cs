using UnityEngine;

/// <summary>
/// Gerenciador de estações e clima dinâmico.
/// </summary>
public class SeasonManager : MonoBehaviour
{
    public enum Season { Spring, Summer, Autumn, Winter }
    public enum Weather { Sunny, Rainy, Stormy, Snowy }

    [Header("Configurações")]
    public float dayLengthInSeconds = 600f; // 10 minutos por dia
    public Season currentSeason = Season.Spring;
    public Weather currentWeather = Weather.Sunny;

    [Header("Referências Visuais")]
    public Light sunLight;
    public Material[] seasonSkyboxes;
    public ParticleSystem rainParticles;
    public ParticleSystem snowParticles;

    private float dayTimer;
    private int dayCount;

    public System.Action<Season> OnSeasonChanged;
    public System.Action<Weather> OnWeatherChanged;

    void Update()
    {
        dayTimer += Time.deltaTime;

        if (dayTimer >= dayLengthInSeconds)
        {
            dayTimer = 0;
            dayCount++;
            AdvanceDay();
        }

        UpdateLighting();
    }

    void AdvanceDay()
    {
        // A cada 28 dias muda a estação
        if (dayCount % 28 == 0)
        {
            currentSeason = (Season)(((int)currentSeason + 1) % 4);
            OnSeasonChanged?.Invoke(currentSeason);
            Debug.Log($"Nova estação: {currentSeason}");
        }

        // Clima aleatório baseado na estação
        ChangeWeather();
    }

    void ChangeWeather()
    {
        float roll = Random.value;

        switch (currentSeason)
        {
            case Season.Spring:
                currentWeather = roll < 0.4f ? Weather.Rainy : Weather.Sunny;
                break;
            case Season.Summer:
                currentWeather = roll < 0.2f ? Weather.Stormy : Weather.Sunny;
                break;
            case Season.Autumn:
                currentWeather = roll < 0.35f ? Weather.Rainy : Weather.Sunny;
                break;
            case Season.Winter:
                currentWeather = roll < 0.6f ? Weather.Snowy : Weather.Sunny;
                break;
        }

        OnWeatherChanged?.Invoke(currentWeather);
        ApplyWeatherEffects();
    }

    void ApplyWeatherEffects()
    {
        if (rainParticles != null)
            rainParticles.gameObject.SetActive(currentWeather == Weather.Rainy || currentWeather == Weather.Stormy);

        if (snowParticles != null)
            snowParticles.gameObject.SetActive(currentWeather == Weather.Snowy);

        Debug.Log($"Clima atual: {currentWeather}");
    }

    void UpdateLighting()
    {
        if (sunLight == null) return;

        // Ciclo dia/noite simples
        float dayProgress = dayTimer / dayLengthInSeconds;
        float intensity = Mathf.Clamp01(Mathf.Sin(dayProgress * Mathf.PI));

        sunLight.intensity = intensity * 1.2f;

        // Cor mais quente no outono, mais fria no inverno
        switch (currentSeason)
        {
            case Season.Autumn:
                sunLight.color = Color.Lerp(Color.white, new Color(1f, 0.7f, 0.4f), 0.4f);
                break;
            case Season.Winter:
                sunLight.color = Color.Lerp(Color.white, new Color(0.8f, 0.9f, 1f), 0.5f);
                break;
            default:
                sunLight.color = Color.white;
                break;
        }
    }

    public bool CanPlantCrop(string cropName)
    {
        // Exemplo simples de restrição por estação
        switch (currentSeason)
        {
            case Season.Winter:
                return cropName.Contains("Inverno") || cropName.Contains("Estufa");
            case Season.Spring:
                return true;
            default:
                return true;
        }
    }
}