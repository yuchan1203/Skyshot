using UnityEngine;
using UnityEngine.SceneManagement;
// 배경음악과 효과음을 재생하는 매니저 
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    [Header("Audio Sources")]
    [SerializeField] private AudioSource _bgmSource;
    [SerializeField] private AudioSource _sfxSource;
    [Header("BGM")]
    [SerializeField] private AudioClip DefaultBgmSound;
    [Header("SFX")]
    [SerializeField] private AudioClip EnemyDeadSound;
    [SerializeField] private AudioClip PlayerDeadSound;
    [SerializeField] private AudioClip GetItemSound;
    [SerializeField] private AudioClip PlayerShootSound;
    [SerializeField] private AudioClip EnemyHitSound;
    [SerializeField] private AudioClip PlayerHitSound;
    [SerializeField] private AudioClip BossSummonSound;
    [SerializeField] private AudioClip GameStartSound;
    [SerializeField] private AudioClip UIButtonClicked;
    [SerializeField] private AudioClip GameClearSound;
    public static bool TryPlaySFX(AudioClip clip)
    {
        if (Instance == null || clip == null || Instance._sfxSource == null) return false;
        Instance._sfxSource.PlayOneShot(clip);
        return true;
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬별 음악 구분 없이 모든 씬에서 같은 기본 BGM을 재생한다.
        PlayDefaultBgm();
    }
    // 외부 호출 호환용 진입점. 모든 씬에서 같은 기본 BGM을 재생한다.
    public void UpdateAndPlayBGM()
    {
        PlayDefaultBgm();
    }
    // 모든 씬에서 같은 BGM(DefaultBgmSound)을 재생한다. 씬별 음악은 지원하지 않는다.
    private void PlayDefaultBgm()
    {
        if (_bgmSource == null) return;
        AudioClip targetClip = DefaultBgmSound;
        _bgmSource.pitch = 1f;
        if (_bgmSource.clip == targetClip) return;
        _bgmSource.clip = targetClip;
        _bgmSource.loop = true;
        if (targetClip != null) _bgmSource.Play();
        else _bgmSource.Stop();
    }
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && _sfxSource != null) _sfxSource.PlayOneShot(clip);
    }
    public void PlayEnemyDeadSound() => PlaySFX(EnemyDeadSound);
    public void PlayPlayerDeadSound() => PlaySFX(PlayerDeadSound);
    public void PlayGetItemSound() => PlaySFX(GetItemSound);
    public void PlayPlayerShootSound() => PlaySFX(PlayerShootSound);
    public void PlayEnemyHitSound() => PlaySFX(EnemyHitSound);
    public void PlayPlayerHitSound() => PlaySFX(PlayerHitSound);
    public void PlayBossSummonSound() => PlaySFX(BossSummonSound);
    public void PlayGameStartSound() => PlaySFX(GameStartSound);
    public void PlayUIButtonClicked() => PlaySFX(UIButtonClicked);
    public void PlayGameClearSound() => PlaySFX(GameClearSound);
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
