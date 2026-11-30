using System.Collections.Generic;
using UnityEngine;

// Falas do narrador, carregadas de Resources/Audio/Narracao
public class Narration : MonoBehaviour
{
    public float volume = 1f;

    static Narration instance;
    AudioSource source;
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    readonly HashSet<string> played = new HashSet<string>();
    float nextChase;
    float nextLost;

    // Função para pegar a narração da cena
    static Narration Get()
    {
        if (instance == null) instance = new GameObject("Narration").AddComponent<Narration>();
        return instance;
    }

    void Awake()
    {
        instance = this;
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = volume;
        foreach (AudioClip c in Resources.LoadAll<AudioClip>("Audio/Narracao")) clips[c.name] = c;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    // Função para tocar uma fala, cortando a anterior
    public static void Play(string name, float delay = 0f)
    {
        Get().PlayClip(name, true, delay);
    }

    // Função para tocar só se nenhuma fala estiver tocando
    public static void PlayIfFree(string name)
    {
        Get().PlayClip(name, false, 0f);
    }

    // Função para tocar uma fala só uma vez na partida
    public static void PlayOnce(string name)
    {
        Narration n = Get();
        if (n.played.Add(name)) n.PlayClip(name, true, 0f);
    }

    // Função para parar a fala
    public static void Stop()
    {
        if (instance != null) instance.source.Stop();
    }

    // Função para a fala do início da perseguição
    public static void Chase()
    {
        Narration n = Get();
        if (Time.time < n.nextChase) return;
        n.nextChase = Time.time + 20f;
        n.PlayClip(Random.value < 0.5f ? "N05_visto_a" : "N06_visto_b", false, 0f);
    }

    // Função para a fala quando a criatura perde o jogador
    public static void Lost()
    {
        Narration n = Get();
        if (Time.time < n.nextLost) return;
        n.nextLost = Time.time + 20f;
        n.PlayClip("N07_despistou", false, 0f);
    }

    // Função para achar o áudio de um prontuário ou bilhete pelo texto
    public static string RecordClip(string texto)
    {
        if (string.IsNullOrEmpty(texto)) return "";
        if (texto.StartsWith("BILHETE")) return "B01_bilhete";
        int i = texto.IndexOf("Nº ");
        if (i < 0 || i + 3 >= texto.Length || !char.IsDigit(texto[i + 3])) return "";
        char n = texto[i + 3];
        return "P0" + n + "_prontuario" + n;
    }

    void PlayClip(string name, bool interrupt, float delay)
    {
        AudioClip clip;
        if (!clips.TryGetValue(name, out clip)) return;
        if (source.isPlaying && !interrupt) return;
        source.Stop();
        source.clip = clip;
        if (delay > 0f) source.PlayDelayed(delay);
        else source.Play();
    }
}
