using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundAudioSource : MonoBehaviour
{
    public AudioSource source;
    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }
    public void playSounds(AudioClip audio)
    {
        if (source == null) return;
        source.PlayOneShot(audio);
        DOVirtual.DelayedCall(audio.length + 0.1f, () =>
        {
            SoundsManager.spawnedSoundAudioSourceList.Remove(this);
            Destroy(gameObject);
        });
    }
}
