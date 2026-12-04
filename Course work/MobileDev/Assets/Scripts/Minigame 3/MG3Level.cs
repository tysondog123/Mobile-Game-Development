using System;
using UnityEngine;

[Serializable]
public class MG3Level
{
    public GameObject Start;
    public Vector2 startPos;
    public GameObject end;
    public Vector2 endPos;
    public GameObject Barrier;
    public Vector2[] barrierPositions;
    public int[] amountOfComponentsAvalible =new int[5];
}
