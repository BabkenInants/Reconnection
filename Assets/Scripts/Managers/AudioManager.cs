using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    private List<AudioSource> musicAudioSources = new List<AudioSource>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    //Plays a specified sfx
    public void PlaySFX(AudioClip clip)
    {
        GameObject temp = new GameObject();
        temp.transform.parent = transform;
        temp.name = clip.name + "SFX";
        AudioSource tempSource = temp.AddComponent<AudioSource>();
        temp.AddComponent<AutoDestroyer>().lifeTime = clip.length + .2f;
        tempSource.clip = clip;
        tempSource.loop = false;
        tempSource.Play();
    }

    //Plays a new music, or change the previous one if there is only one playing now
    public void PlayMusic(AudioClip clip, bool change = false, float endVolume = 1f, float enableDuration = 1f, float disableDuration = 1f)
    {
        if (change && musicAudioSources.Count == 1)
            StartCoroutine(ChangeMusicRoutine(clip, musicAudioSources[0].clip, false, endVolume, enableDuration, disableDuration));
        else StartCoroutine(ChangeMusicRoutine(clip, null, true, endVolume, enableDuration));
    }

    //Stops all music sources and deletes them
    public void StopMusic()
    {
        foreach (AudioSource source in musicAudioSources)
            StartCoroutine(AudioVolumeFade(source, source.volume, 0, .5f, true));
    }

    private IEnumerator ChangeMusicRoutine(AudioClip newClip, AudioClip previousClip = null, bool playAsNewClip = true,
    float endVolume = 1f, float enableDuration = 1f, float disableDuration = 1f)
    {
        Debug.Log("Change Music: " + newClip.name);
        if (!playAsNewClip)
        {
            AudioSource tempSource = null;
            foreach (AudioSource source in musicAudioSources)
                if (source.clip == previousClip)
                {
                    tempSource = source;
                    break;
                }
            if (tempSource == null) playAsNewClip = true;
            else
            {
                yield return AudioVolumeFade(tempSource, tempSource.volume, 0, disableDuration);
                tempSource.clip = newClip;
                tempSource.Play();
                yield return AudioVolumeFade(tempSource, 0, endVolume, enableDuration);
            }
        }
        if (playAsNewClip)
        {
            GameObject temp = new GameObject();
            temp.transform.parent = transform;
            temp.name = "MusicAudioSource";
            AudioSource tempSource = temp.AddComponent<AudioSource>();
            musicAudioSources.Add(tempSource);
            tempSource.Stop();
            tempSource.clip = newClip;
            tempSource.loop = true;
            tempSource.volume = 0;
            tempSource.Play();
            yield return AudioVolumeFade(tempSource, 0, endVolume, enableDuration);
        }
    }

    private IEnumerator AudioVolumeFade(AudioSource source, float startVolume, float endVolume, float duration, bool destroy = false)
    {
        float elapsedTime = 0;
        while (duration > elapsedTime)
        {
            if (!source) yield break;
            elapsedTime += Time.deltaTime;
            source.volume = Mathf.Lerp(startVolume, endVolume, elapsedTime / duration);
            yield return null;
        }
        if (!source) yield break;
        source.volume = endVolume;
        if (destroy)
        {
            musicAudioSources.Remove(source);
            Destroy(source.gameObject);
        }
    }
}