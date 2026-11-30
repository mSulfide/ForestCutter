using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Context : MonoBehaviour
{
    public static Context Instance { get; private set; }

    public static Game Game => Instance.GetComponent<Game>();
    public static StatisticCollector Stats => Instance.GetComponent<StatisticCollector>();

    public static Storage Storage => Instance != null ? Instance._storage : null;

    public static Saves Saves => Instance != null ? Instance._saves : null;

    private Storage _storage;
    private Saves _saves;

    public static bool Exist() => Instance != null;

    public static AudioPlayer GetAudioPlayer() => FindAnyObjectByType<AudioPlayer>();

    public static ParticlePlayer GetParticlePlayer() => FindAnyObjectByType<ParticlePlayer>();

    public static UIWindowManager GetUIWindowManager() => FindAnyObjectByType<UIWindowManager>();

    private void Awake()
    {
        Initialize();
    }

    private void Start()
    {
        InitializeServices();
    }

    private void Initialize()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.LogWarning("Multiple Context instances detected. Destroying duplicate.");
            Destroy(gameObject);
        }
    }

    private void InitializeServices()
    {
        _storage = new();
        _saves = new();
    }

    private T GetOrAddComponent<T>() where T : Component => TryGetComponent(out T component) ? component : gameObject.AddComponent<T>();
}