using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Sistema principal de agricultura com funções especiais.
/// </summary>
public class FarmingSystem : MonoBehaviour
{
    [Header("Ferramentas")]
    public float magicHoeGrowthBoost = 2.5f;      // Acelera crescimento
    public float rainCloudDuration = 15f;         // Duração da chuva localizada
    public float rainCloudRadius = 8f;

    [Header("Sementes Especiais")]
    public GameObject[] specialSeedPrefabs;

    private Dictionary<Vector3Int, PlantData> plantedCrops = new Dictionary<Vector3Int, PlantData>();

    public enum ToolType
    {
        None,
        Hoe,
        WateringCan,
        MagicHoe,
        RainMaker,
        SpecialSeed
    }

    public ToolType currentTool = ToolType.Hoe;

    void Update()
    {
        // Troca de ferramentas (1-5)
        if (Input.GetKeyDown(KeyCode.Alpha1)) currentTool = ToolType.Hoe;
        if (Input.GetKeyDown(KeyCode.Alpha2)) currentTool = ToolType.WateringCan;
        if (Input.GetKeyDown(KeyCode.Alpha3)) currentTool = ToolType.MagicHoe;
        if (Input.GetKeyDown(KeyCode.Alpha4)) currentTool = ToolType.RainMaker;
        if (Input.GetKeyDown(KeyCode.Alpha5)) currentTool = ToolType.SpecialSeed;

        if (Input.GetMouseButtonDown(0))
        {
            UseTool();
        }
    }

    void UseTool()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            Vector3Int cell = Vector3Int.RoundToInt(hit.point);

            switch (currentTool)
            {
                case ToolType.Hoe:
                    TillSoil(cell);
                    break;
                case ToolType.WateringCan:
                    WaterPlant(cell);
                    break;
                case ToolType.MagicHoe:
                    UseMagicHoe(cell);
                    break;
                case ToolType.RainMaker:
                    CreateLocalRain(hit.point);
                    break;
                case ToolType.SpecialSeed:
                    PlantSpecialSeed(cell);
                    break;
            }
        }
    }

    void TillSoil(Vector3Int cell)
    {
        Debug.Log($"Solo arado em {cell}");
        // Aqui você ativaria o visual de terra arada
    }

    void WaterPlant(Vector3Int cell)
    {
        if (plantedCrops.TryGetValue(cell, out PlantData plant))
        {
            plant.isWatered = true;
            Debug.Log($"Planta regada em {cell}");
        }
    }

    /// <summary>
    /// Função especial: Enxada Mágica - acelera o crescimento da planta.
    /// </summary>
    void UseMagicHoe(Vector3Int cell)
    {
        if (plantedCrops.TryGetValue(cell, out PlantData plant))
        {
            plant.growthProgress += magicHoeGrowthBoost;
            Debug.Log($"Enxada mágica usada! Progresso: {plant.growthProgress}");

            if (plant.growthProgress >= plant.maxGrowth)
            {
                plant.isReadyToHarvest = true;
                Debug.Log("Planta pronta para colheita!");
            }
        }
        else
        {
            TillSoil(cell);
        }
    }

    /// <summary>
    /// Função especial: Cria uma nuvem de chuva localizada.
    /// </summary>
    void CreateLocalRain(Vector3 position)
    {
        Debug.Log($"Chuva localizada criada em {position} por {rainCloudDuration} segundos");

        // Aqui você instanciaria um efeito de partícula de chuva
        // e regaria automaticamente todas as plantas dentro do raio

        Collider[] hits = Physics.OverlapSphere(position, rainCloudRadius);
        foreach (var hit in hits)
        {
            Vector3Int cell = Vector3Int.RoundToInt(hit.transform.position);
            if (plantedCrops.TryGetValue(cell, out PlantData plant))
            {
                plant.isWatered = true;
            }
        }
    }

    /// <summary>
    /// Função especial: Planta semente com poderes.
    /// </summary>
    void PlantSpecialSeed(Vector3Int cell)
    {
        if (plantedCrops.ContainsKey(cell)) return;

        if (specialSeedPrefabs != null && specialSeedPrefabs.Length > 0)
        {
            int index = Random.Range(0, specialSeedPrefabs.Length);
            GameObject seed = Instantiate(specialSeedPrefabs[index], cell, Quaternion.identity);

            PlantData data = new PlantData
            {
                growthProgress = 0,
                maxGrowth = 10,
                isWatered = false,
                isReadyToHarvest = false,
                isSpecial = true,
                powerType = (PlantPower)Random.Range(0, 3)
            };

            plantedCrops[cell] = data;
            Debug.Log($"Semente especial plantada! Poder: {data.powerType}");
        }
    }

    public void Harvest(Vector3Int cell)
    {
        if (plantedCrops.TryGetValue(cell, out PlantData plant) && plant.isReadyToHarvest)
        {
            if (plant.isSpecial)
            {
                ApplySpecialPower(plant.powerType);
            }

            plantedCrops.Remove(cell);
            Debug.Log("Colheita realizada!");
        }
    }

    void ApplySpecialPower(PlantPower power)
    {
        switch (power)
        {
            case PlantPower.Heal:
                Debug.Log("Fruta de Cura consumida! +50 HP");
                break;
            case PlantPower.Speed:
                Debug.Log("Fruta de Velocidade! +30% velocidade por 60s");
                break;
            case PlantPower.NightVision:
                Debug.Log("Fruta de Visão Noturna ativada!");
                break;
        }
    }
}

[System.Serializable]
public class PlantData
{
    public float growthProgress;
    public float maxGrowth;
    public bool isWatered;
    public bool isReadyToHarvest;
    public bool isSpecial;
    public PlantPower powerType;
}

public enum PlantPower
{
    Heal,
    Speed,
    NightVision
}