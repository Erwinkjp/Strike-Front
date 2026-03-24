using System;
using System.Collections.Generic;
using StrikeFront.Core;
using UnityEngine;

namespace StrikeFront.Gameplay
{
    [CreateAssetMenu(menuName = "Strike Front/Level Data", fileName = "Level_")]
    public class LevelData : ScriptableObject
    {
        [Tooltip("Displayed name in level list UI.")]
        public string displayName;

        [Tooltip("Target play length used with forward speed to set track length.")]
        [Min(15f)] public float durationSeconds = 50f;

        [Tooltip("Runner forward speed for this level.")]
        [Min(0.5f)] public float forwardSpeed = 10f;

        [Min(1)] public int startingSquadCount = 5;

        [Tooltip("Gates placed along the track from start (0) to end (1).")]
        public List<GateRowData> gates = new List<GateRowData>();
    }

    [Serializable]
    public class GateRowData
    {
        [Range(0f, 1f)] public float normalizedDistance;

        public GateEffect leftGate = new GateEffect { Operation = GateOperation.Subtract, Value = 2 };
        public GateEffect rightGate = new GateEffect { Operation = GateOperation.Multiply, Value = 3 };
    }
}
