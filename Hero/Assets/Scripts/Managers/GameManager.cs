using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Nivel Actual")]
    public int currentLevel = 0;

    [Header("Jugador")]
    public Transform player;
    public PlayerHealth playerHealth;
    public Transform levelStartPoint;

    [Header("NPCs")]
    public List<GameObject> npcPrefabs;
    public List<Transform> npcDestinations;
    public List<TextAsset> npcStartDialogues;
    public List<TextAsset> npcEndDialogues;

    [Header("Enemigos")]
    public List<GameObject> enemyPrefabs;
    public List<Transform> enemySpawnZones;
    public List<int> enemiesPerLevel;

    [Header("Configuracion del Juego")]
    public int totalLogicalLevels = 4;

    [Header("Zonas del Nivel")]
    public List<GameObject> levelColliders;

    [Header("Final del Juego")]
    public GameObject portalPrefab;
    public Transform portalSpawnPoint;

    [Header("Audio")]
    public AudioClip backgroundMusic;
    private AudioSource musicSource;

    private List<GameObject> currentEnemies = new List<GameObject>();
    private GameObject activeNPC;

    private bool levelFinished = false;
    private bool isSecondInteraction = false;
    private bool isLastLevel = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = 0.6f; // ajusta volumen si quieres
    }

    private void Start()
    {
        StartCoroutine(StartLevelSequence());
        musicSource.Play();
    }

    private IEnumerator StartLevelSequence()
    {
        bool isFinalSequence = currentLevel == totalLogicalLevels;
        Debug.Log($"Iniciando nivel: {currentLevel}. ¿Es final? {isFinalSequence}");

        if (isFinalSequence)
        {
            isLastLevel = true;
        }
        else
        {
            isLastLevel = false;
        }
        Debug.Log(currentLevel);

        ClearNPCs();
        isSecondInteraction = false;
        SpawnNPC();
        yield return new WaitUntil(() => AllNPCsInteracted());

        if (!isLastLevel)
        {
            SpawnEnemies();
            yield return new WaitUntil(() => AllEnemiesDefeated());

            levelFinished = true;

            ClearNPCs();
            isSecondInteraction = true;
            SpawnNPC();
            yield return new WaitUntil(() => AllNPCsInteracted());
            

            playerHealth.RestoreToFull();
            DisableLevelColliders();

            currentLevel++;

            isLastLevel = currentLevel == totalLogicalLevels;

            StartCoroutine(StartLevelSequence());
        }
        else
        {
            yield return new WaitUntil(() => AllNPCsInteracted());
            levelFinished = true;

            ClearNPCs();
            isSecondInteraction = true;
            SpawnNPC();
            yield return new WaitUntil(() => AllNPCsInteracted());

            if (portalPrefab != null && portalSpawnPoint != null)
            {
                Instantiate(portalPrefab, portalSpawnPoint.position, portalSpawnPoint.rotation);
            }
        }
    }

    private void ClearNPCs()
    {
        if (activeNPC != null)
        {
            Destroy(activeNPC);
            activeNPC = null;
        }
    }

    private void SpawnNPC()
    {
        GameObject prefab = npcPrefabs[currentLevel];
        GameObject npc = Instantiate(prefab, GetNPCSpawnPosition(), Quaternion.identity);
        activeNPC = npc;

        Vector3 lookAtPosition = new Vector3(player.position.x, npc.transform.position.y, player.position.z);
        npc.transform.LookAt(lookAtPosition);
        npc.transform.rotation = Quaternion.Euler(0, npc.transform.rotation.eulerAngles.y, 0);

        var npcMove = npc.GetComponent<NPCMovement>();
        if (npcMove != null)
        {
            npcMove.player = player;
            npcMove.interactionDone = false;

            if (currentLevel < npcDestinations.Count && npcDestinations[currentLevel] != null)
                npcMove.SetDestination(npcDestinations[currentLevel]);
            
        }

        var trigger = npc.GetComponent<DialogueTriggerNPC>();
        if (trigger != null)
        {
            trigger.IsInteractable = true;
        }
    }

    private Vector3 GetNPCSpawnPosition()
    {
        float forwardDistance = 2f;
        return player.position + player.forward * forwardDistance;
    }

    private bool AllNPCsInteracted()
    {
        if (activeNPC == null) return true;

        var move = activeNPC.GetComponent<NPCMovement>();
        return move == null || move.interactionDone;
    }

    private void SpawnEnemies()
    {
        if (currentLevel >= enemiesPerLevel.Count || currentLevel >= enemySpawnZones.Count)
        {
            Debug.LogWarning("No hay datos de enemigos o zonas para este nivel: " + currentLevel);
            return;
        }

        for (int i = 0; i < enemiesPerLevel[currentLevel]; i++)
        {
            Transform zone = enemySpawnZones[currentLevel];
            int index = Random.Range(0, enemyPrefabs.Count);
            Vector3 spawnPosition = GetRandomPointInZone(zone);
            GameObject enemy = Instantiate(enemyPrefabs[index], spawnPosition, Quaternion.identity);
            currentEnemies.Add(enemy);
            Debug.Log("Enemigo creado");

            // ASIGNACION DEL PLAYER AL ENEMIGO
            EnemiesMovement enemyMovement = enemy.GetComponent<EnemiesMovement>();
            if (enemyMovement != null)
            {
                enemyMovement.player = player;
            }
            else
            {
                Debug.LogWarning("El enemigo instanciado no tiene el componente EnemiesMovement.");
            }
        }
    }

    private Vector3 GetRandomPointInZone(Transform zone)
    {
        Collider zoneCollider = zone.GetComponent<Collider>();
        if (zoneCollider == null)
        {
            Debug.LogWarning("Spawn zone no tiene un Collider asignado.");
            return zone.position;
        }

        Bounds bounds = zoneCollider.bounds;

        float x = Random.Range(bounds.min.x, bounds.max.x);
        float z = Random.Range(bounds.min.z, bounds.max.z);
        float y = bounds.min.y;

        Vector3 randomPoint = new Vector3(x, y, z);

        // Opcional: ajustar Y para que no este por debajo del suelo
        randomPoint.y = Terrain.activeTerrain ? Terrain.activeTerrain.SampleHeight(randomPoint) : y;

        return randomPoint;
    }


    private bool AllEnemiesDefeated()
    {
        currentEnemies.RemoveAll(e => e == null);
        return currentEnemies.Count == 0;
    }

    private void ClearEnemies()
    {
        foreach (GameObject enemy in currentEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        currentEnemies.Clear();
    }

    private void DisableLevelColliders()
    {
        if (currentLevel < levelColliders.Count)
        {
            levelColliders[currentLevel].SetActive(false);
        }
        else
        {
            return;
        }
    }

    public void OnPlayerDeath()
    {
        StartCoroutine(RespawnPlayer());
    }

    private IEnumerator RespawnPlayer()
    {
        ClearEnemies();
        yield return new WaitForSeconds(1.5f);
        player.position = levelStartPoint.position;
        playerHealth.RestoreToFull();
        StartCoroutine(StartLevelSequence());
    }

    private void Update()
    {
        CheckDialogueInput();
    }

    private void CheckDialogueInput()
    {
        if (Input.GetKeyDown(KeyCode.E) && !DialogueManager.GetInstance().dialogueIsPlaying)
        {
            Debug.Log("Se presiono E");

            if (activeNPC != null)
            {
                DialogueTriggerNPC trigger = activeNPC.GetComponent<DialogueTriggerNPC>();
                NPCMovement movement = activeNPC.GetComponent<NPCMovement>();

                if (trigger != null && trigger.IsPlayerInRange && movement != null && !movement.interactionDone)
                {
                    Debug.Log("Interactuando con NPC valido en rango");

                    TextAsset dialogue = GetDialogueForNPC();
                    if (dialogue != null)
                    {
                        DialogueManager.GetInstance().EnterDialogueMode(dialogue);
                        StartCoroutine(WaitToAllowMovement(movement));
                    }
                }
            }
        }
    }

    private TextAsset GetDialogueForNPC()
    {
        if (!isSecondInteraction && currentLevel < npcStartDialogues.Count)
            return npcStartDialogues[currentLevel];

        if (isSecondInteraction && currentLevel < npcEndDialogues.Count)
            return npcEndDialogues[currentLevel];

        return null;
    }

    private IEnumerator WaitToAllowMovement(NPCMovement movement)
    {
        yield return new WaitUntil(() => !DialogueManager.GetInstance().dialogueIsPlaying);

        movement.interactionDone = true;
        
    }

    public void RestartGame()
    {
        currentLevel = 0;
        isSecondInteraction = false;
        isLastLevel = false;
        levelFinished = false;

        ClearEnemies();
        ClearNPCs();

        // Restaurar salud y posicion del jugador
        if (playerHealth != null) playerHealth.RestoreToFull();
        if (player != null && levelStartPoint != null) player.position = levelStartPoint.position;

        // Opcional: resetear cualquier otra cosa que necesites

        // Cargar la escena inicial (ej. MainMenu o primer nivel)
        SceneManager.LoadScene("MenuInicio"); // o "Nivel1" si quieres saltarte el menu

    }

}
