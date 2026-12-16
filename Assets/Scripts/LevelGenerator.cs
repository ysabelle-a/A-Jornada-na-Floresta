
using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    private Sprite[] blockSprites;
    private Sprite finishTreeSprite;
    private Sprite bushSprite;

    private GameObject stageRoot;

    private List<GameObject> enemies = new List<GameObject>();
    private List<float> enemyStartPositions = new List<float>();

    public float enemySpeed = 3f;
    public float enemyDistance = 2f;

    public int currentLevel = 1;
    public int totalLevels = 3;

    private bool changingLevel = false;

    void Start()
    {
        blockSprites = Resources.LoadAll<Sprite>("Player/idle");

        if (blockSprites.Length == 0)
        {
            Debug.LogError("Sprites não encontrados em Resources/Player/idle!");
            return;
        }

        Sprite[] propSprites = Resources.LoadAll<Sprite>("Props/props");

        foreach (Sprite sprite in propSprites)
        {
            if (sprite.name == "props_9")
                finishTreeSprite = sprite;

            if (sprite.name == "props_5")
                bushSprite = sprite;
        }

        if (finishTreeSprite == null)
        {
            Debug.LogError("Não encontrei props_9 em Resources/Props/props!");
            return;
        }

        if (bushSprite == null)
        {
            Debug.LogError("Não encontrei props_5 em Resources/Props/props!");
            return;
        }

        CreateBackground("Layer_03", -30);
        CreateBackground("Layer_02", -20);
        CreateBackground("Layer_01", -10);

        BuildStage();
    }

    void Update()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] == null)
                continue;

            float movement = Mathf.PingPong(
                Time.time * enemySpeed,
                enemyDistance * 2f
            );

            float newX = enemyStartPositions[i] - enemyDistance + movement;

            enemies[i].transform.position = new Vector3(
                newX,
                enemies[i].transform.position.y,
                enemies[i].transform.position.z
            );
        }
    }

    void BuildStage()
    {
        stageRoot = new GameObject("StageObjects");

        enemies.Clear();
        enemyStartPositions.Clear();

        CreateGround();

        if (currentLevel == 1)
        {
            // Arbustos flutuantes: plataformas
            CreateBushPlatform(5, -1.5f, 3f);
            CreateBushPlatform(10, 0f, 3f);
            CreateBushPlatform(15, -1f, 3f);
            CreateBushPlatform(20, 0.5f, 3f);
            CreateBushPlatform(25, -1f, 3f);

            CreateCollectible(4, -1.5f);
            CreateCollectible(9, -1.5f);
            CreateCollectible(14, -0.2f);
            CreateCollectible(19, 1f);
            CreateCollectible(25, -0.2f);

            CreateEnemy(12, -1.8f);
            CreateEnemy(28, -1.8f);
        }
        else if (currentLevel == 2)
        {
            CreateBushPlatform(5, -1f, 3f);
            CreateBushPlatform(10, 0.5f, 3f);
            CreateBushPlatform(15, -0.5f, 3f);
            CreateBushPlatform(21, 0.5f, 3f);
            CreateBushPlatform(27, -0.5f, 3f);

            CreateCollectible(4, -1f);
            CreateCollectible(10, 1f);
            CreateCollectible(16, 0f);
            CreateCollectible(22, 1f);
            CreateCollectible(29, 0f);

            CreateEnemy(9, -1.8f);
            CreateEnemy(18, -1.8f);
            CreateEnemy(28, -1.8f);
        }
        else
        {
            CreateBushPlatform(5, -0.5f, 3f);
            CreateBushPlatform(11, 0.5f, 3f);
            CreateBushPlatform(17, -0.5f, 3f);
            CreateBushPlatform(23, 0.5f, 3f);
            CreateBushPlatform(29, -0.5f, 3f);

            CreateCollectible(4, 0f);
            CreateCollectible(10, 1f);
            CreateCollectible(16, 0f);
            CreateCollectible(22, 1f);
            CreateCollectible(28, 0f);

            CreateEnemy(8, -1.8f);
            CreateEnemy(15, -1.8f);
            CreateEnemy(22, -1.8f);
            CreateEnemy(29, -1.8f);
        }

        CreateFinish(35, -1.5f);

        Debug.Log("Fase " + currentLevel + " criada!");
    }

    public void CompleteLevel()
    {
        if (changingLevel)
            return;

        changingLevel = true;

        PlayerController player =
            FindFirstObjectByType<PlayerController>();

        if (currentLevel >= totalLevels)
        {
            if (player != null)
                player.WinGame();

            Debug.Log("JOGO CONCLUÍDO!");
            return;
        }

        currentLevel++;

        Destroy(stageRoot);

        BuildStage();

        if (player != null)
            player.PrepareNextLevel();

        changingLevel = false;

        Debug.Log("Avançou para a fase " + currentLevel);
    }

    void CreateGround()
    {
        CreateBlock(
            "Ground_Generated",
            new Vector2(12, -3),
            new Vector2(60, 1),
            new Color(0.25f, 0.5f, 0.2f)
        );
    }

    // Arbustos flutuantes que funcionam como plataformas
    void CreateBushPlatform(float x, float y, float width)
    {
        GameObject platform = new GameObject("BushPlatform");
        platform.transform.SetParent(stageRoot.transform);

        platform.transform.position = new Vector3(x, y, 0);

        SpriteRenderer sr = platform.AddComponent<SpriteRenderer>();
        sr.sprite = bushSprite;
        sr.sortingOrder = 20;

        float originalWidth = bushSprite.bounds.size.x;

        float scaleX = width / originalWidth;
        float scaleY = 0.8f;

        platform.transform.localScale = new Vector3(
            scaleX,
            scaleY,
            1f
        );

        BoxCollider2D box = platform.AddComponent<BoxCollider2D>();
        box.size = bushSprite.bounds.size;
        box.offset = Vector2.zero;
        box.isTrigger = false;

        platform.tag = "Untagged";
    }

    void CreateCollectible(float x, float y)
    {
        GameObject item = new GameObject("Collectible");
        item.transform.SetParent(stageRoot.transform);

        item.transform.position = new Vector3(x, y, 0);
        item.transform.localScale = new Vector3(0.45f, 0.45f, 1);

        SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
        sr.sprite = blockSprites[0];
        sr.color = Color.yellow;
        sr.sortingOrder = 25;

        CircleCollider2D circle = item.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
    }

    void CreateEnemy(float x, float y)
    {
        GameObject enemy = new GameObject("Enemy");
        enemy.transform.SetParent(stageRoot.transform);

        enemy.transform.position = new Vector3(x, y, 0);
        enemy.transform.localScale = new Vector3(0.8f, 0.8f, 1);

        SpriteRenderer sr = enemy.AddComponent<SpriteRenderer>();
        sr.sprite = blockSprites[0];
        sr.color = Color.magenta;
        sr.sortingOrder = 30;

        BoxCollider2D box = enemy.AddComponent<BoxCollider2D>();
        box.isTrigger = false;

        enemies.Add(enemy);
        enemyStartPositions.Add(x);
    }

    void CreateFinish(float x, float y)
    {
        GameObject finish = new GameObject("Finish");
        finish.transform.SetParent(stageRoot.transform);

        finish.transform.position = new Vector3(x, y, 0);
        finish.transform.localScale = Vector3.one;

        SpriteRenderer sr = finish.AddComponent<SpriteRenderer>();
        sr.sprite = finishTreeSprite;
        sr.sortingOrder = 30;

        BoxCollider2D box = finish.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = sr.sprite.bounds.size * 0.8f;
        box.offset = Vector2.zero;
    }

    void CreateBlock(
        string objectName,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        GameObject obj = new GameObject(objectName);
        obj.transform.SetParent(stageRoot.transform);

        obj.transform.position = position;
        obj.transform.localScale = size;

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = blockSprites[0];
        sr.color = color;
        sr.sortingOrder = 10;

        BoxCollider2D box = obj.AddComponent<BoxCollider2D>();
        box.size = Vector2.one;
        box.isTrigger = false;

        obj.tag = "Ground";
    }

    void CreateBackground(string fileName, int sortingOrder)
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>(
            "Background/" + fileName
        );

        if (sprites.Length == 0)
        {
            Debug.LogError("Não encontrei: " + fileName);
            return;
        }

        Camera cam = Camera.main;

        if (cam == null)
        {
            Debug.LogError("Câmera principal não encontrada!");
            return;
        }

        Sprite backgroundSprite = sprites[0];

        float height = cam.orthographicSize * 2f;
        float width = height * cam.aspect;

        for (int i = 0; i < 5; i++)
        {
            GameObject background = new GameObject(
                fileName + "_" + i
            );

            background.transform.position = new Vector3(
                -width / 2f + width * i,
                0f,
                0f
            );

            SpriteRenderer sr =
                background.AddComponent<SpriteRenderer>();

            sr.sprite = backgroundSprite;
            sr.sortingOrder = sortingOrder;

            background.transform.localScale = new Vector3(
                width / sr.bounds.size.x,
                height / sr.bounds.size.y,
                1f
            );
        }
    }
}
