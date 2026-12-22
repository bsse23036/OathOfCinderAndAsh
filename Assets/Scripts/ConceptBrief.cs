using UnityEngine;

[CreateAssetMenu(fileName = "ConceptBriefData", menuName = "CS464/Concept Brief Data")]
public class ConceptBrief : ScriptableObject
{
    [Header("Concept Summary")]
    public string oneSentenceConcept = "Their raid took his village, so Arthur takes back the road one blast at a time.";
    public string coreVerb = "Blast";
    public string primaryCost = "Visor Heat";
    public int levelCount = 5;

    [Header("MDA & Player Profile")]
    public string primaryAesthetic = "Challenge";
    public string secondaryAesthetic = "Sensation";
    public string primaryPlayerType = "Achiever";
    public string secondaryPlayerType = "Explorer";

    [Header("Level Timing")]
    public float levelLoopMinutesMin = 10.0f;
    public float levelLoopMinutesMax = 20.0f;

    [Header("Visor Heat Constants")]
    public float baseMaxVisorHeat = 45.0f;       // single source for the base ceiling
    public float heatCapacitorBonus = 10.0f;     // added per upgrade at runtime
    public int maxHeatCapacitorUpgrades = 3;
    public float standardBlastCost = 12.0f;
    public float heatVentedPerNode = 25.0f;
    public float baseMovementSpeed = 4.0f;

    [Header("Linear Progression")]
    public bool enableLinearLevelOrder = true;
    public bool enableLocalShortcuts = true;
    public string[] abilityUnlockOrder = {
        "OpticBlast",
        "RecoilDash",
        "RicochetLens",
        "HeatCapacitor"
    };

    [Header("Explicit Non-Goals")]
    public bool enableOpenWorldMap = false;
    public bool enableInventoryCrafting = false;
    public bool enableDialogueSystem = false;
    public bool enableCustomBossAI = false;
}