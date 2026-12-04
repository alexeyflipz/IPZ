using UnityEngine;
using System;

public class Player
{
    public event Action<int> OnHealthChanged;

    public int Health { get; private set; } = 100;

    public void TakeDamage(int amount)
    {
        int oldHealth = Health;
        Health = Mathf.Max(0, Health - amount);

        if (oldHealth != Health)
            OnHealthChanged?.Invoke(Health);
    }
}

public class HealthUI
{
    public int DisplayHealth = 100;

    public void UpdateHealth(int health)
    {
        DisplayHealth = health;
        Debug.Log("UI: Player health = " + health);
    }
}

public class AudioManager
{
    private AudioSource source;

    public AudioManager(AudioSource source)
    {
        this.source = source;
    }

    public void PlayDamageSound(int health)
    {
        source.Play();
        Debug.Log("Audio: Damage sound played");
    }
}

public class Lab12_Observer : MonoBehaviour
{
    private Player player;
    private HealthUI healthUI;
    private AudioManager audioManager;

    private int result;
    private event Action TestEvent;

    void Start()
    {
        player = new Player();
        healthUI = new HealthUI();

        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.volume = 0.3f;

        int rate = 44100;
        float[] samples = new float[rate / 4];

        for (int i = 0; i < samples.Length; i++)
        {
            samples[i] = Mathf.Sin(
                2f * Mathf.PI * 440f * i / rate
            ) * (1f - (float)i / samples.Length);
        }

        source.clip = AudioClip.Create(
            "DamageSound", samples.Length,
            1, rate, false
        );

        source.clip.SetData(samples, 0);

        audioManager = new AudioManager(source);

        player.OnHealthChanged += healthUI.UpdateHealth;
        player.OnHealthChanged += audioManager.PlayDamageSound;

        Debug.Log("Observers subscribed");
        Debug.Log("Initial health: 100");

        ComparePerformance();
    }

    void Increment()
    {
        result++;
    }

    void ComparePerformance()
    {
        int iterations = 1000000;

        TestEvent += Increment;

        // Warm-up
        Increment();
        TestEvent?.Invoke();

        result = 0;

        var timer = new System.Diagnostics.Stopwatch();

        timer.Start();

        for (int i = 0; i < iterations; i++)
            Increment();

        timer.Stop();

        Debug.Log("Direct calls: " +
            timer.Elapsed.TotalMilliseconds + " ms");

        timer.Restart();

        for (int i = 0; i < iterations; i++)
            TestEvent?.Invoke();

        timer.Stop();

        Debug.Log("Observer calls: " +
            timer.Elapsed.TotalMilliseconds + " ms");

        Debug.Log("Total operations: " + result);

        TestEvent -= Increment;
    }

    void OnGUI()
    {
        if (player == null)
            return;

        GUI.Label(new Rect(20, 20, 250, 30),
            "Health: " + healthUI.DisplayHealth);

        if (GUI.Button(new Rect(20, 60, 200, 40),
            "Take 10 damage"))
        {
            player.TakeDamage(10);
        }

        if (GUI.Button(new Rect(20, 110, 200, 40),
            "Take 25 damage"))
        {
            player.TakeDamage(25);
        }
    }

    void OnDestroy()
    {
        if (player != null)
        {
            player.OnHealthChanged -= healthUI.UpdateHealth;
            player.OnHealthChanged -= audioManager.PlayDamageSound;
        }
    }
}