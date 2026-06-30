using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class SkipStory : MonoBehaviour
{
    public PlayableDirector director;

    public void Skip()
    {
        director.time = director.duration;
    }
}
