using UnityEngine;


public class SoundManager : Singleton<SoundManager>
{
    // --------------------------------------------------------------
    // Public Classes:
    // ---------------
    //  SoundAudioClip
    // --------------------------------------------------------------

    #region .  Public Classes  .

    [System.Serializable]
    public class SoundAudioClip
    {
        public SoundManager.Sounds sound;
        public AudioClip           audioClip;

    }   // class SoundAudioClip

    #endregion


    // -------------------------------------------------------------------------
    // Public Enumerations:
    // --------------------
    //   Sounds
    // -------------------------------------------------------------------------

    #region .  Public Enumerations  .

    public enum Sounds
    {
        Ball_Hit_Paddle,
        Ball_Hit_Wall_Bottom,
        Ball_Hit_Wall_Left,
        Ball_Hit_Wall_Right,
        Ball_Hit_Wall_Top,
        Brick_Cracked_1,
        Brick_Cracked_2,
        Brick_Destroyed_1,
        Brick_Destroyed_2,
        Explosion_1,
        Game_Over_1,
        Game_Over_2,
        New_High_Score,
        Pop_1,
        Pop_2,
        Pop_3,
        Pop_4,
        Pop_5,
        Pop_6,
        Pop_7,
        Pop_8
    }

    #endregion


    // --------------------------------------------------------------
    // Public Properties:
    // ------------------
    //   AudioSource
    //   SoundAudioClips
    // --------------------------------------------------------------

    #region .  Public Properties  .

    public AudioSource      Audio;
    public SoundAudioClip[] SoundAudioClips;

    #endregion


    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   PlaySound() - sound
    //   PlaySound() - name
    // -------------------------------------------------------------------------

    #region .  PlaySound() - sound  .
    // -------------------------------------------------------------------------
    //   Method.......:  PlaySound()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void PlaySound(Sounds sound)
    {
        Audio.PlayOneShot(this.GetAudioClip(sound));

    }   // PlaySound()
    #endregion


    #region .  PlaySound() - name  .
    // -------------------------------------------------------------------------
    //   Method.......:  PlaySound()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    public void PlaySound(string name)
    {
        Audio.PlayOneShot(this.GetAudioClip(name));

    }   // PlaySound()
    #endregion


    // -------------------------------------------------------------------------
    // Private Methods:
    // ----------------
    //   GetAudioClip() - sound
    //   GetAudioClip() - name
    // -------------------------------------------------------------------------

    #region .  GetAudioClip() - sound  .
    // -------------------------------------------------------------------------
    //  Method.......:  GetAudioClip()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    private AudioClip GetAudioClip(Sounds sound)
    {
        foreach (SoundAudioClip soundAudioClip in Instance.SoundAudioClips)
        {
            if (soundAudioClip.sound == sound)
            {
                return soundAudioClip.audioClip;
            }
        }

        Debug.Log($"Sound {sound} is not found!");
        return null;

    }   // GetAudioClip()
    #endregion


    #region .  GetAudioClip() - name  .
    // -------------------------------------------------------------------------
    //   Method.......:  GetAudioClip()
    //   Description..:  
    //   Parameters...:  None
    //   Returns......:  Nothing
    // -------------------------------------------------------------------------
    private AudioClip GetAudioClip(string name)
    {
        foreach (SoundAudioClip soundAudioClip in Instance.SoundAudioClips)
        {
            if (soundAudioClip.sound.ToString() == name)
            {
                return soundAudioClip.audioClip;
            }
        }

        //Debug.Log($"Sound {name} is not found!");
        return null;

    }   // GetAudioClip()
    #endregion


}   // class SoundManager
