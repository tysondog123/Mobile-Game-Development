using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int version = 1;
    public int saveCounter=0;
    List<int> MG1HighScores;
    public int MG3LevelUnlock = 0;

}
