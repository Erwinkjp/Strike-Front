using System;
using UnityEngine;

namespace StrikeFront.Core
{
    public enum GateOperation
    {
        Add,
        Subtract,
        Multiply,
        Divide
    }

    [Serializable]
    public struct GateEffect
    {
        public GateOperation Operation;
        public int Value;

        public static GateEffect Parse(string label)
        {
            if (string.IsNullOrWhiteSpace(label))
                return new GateEffect { Operation = GateOperation.Add, Value = 0 };

            label = label.Trim().Replace(" ", string.Empty);
            if (label.StartsWith("x", StringComparison.OrdinalIgnoreCase))
            {
                if (label.Length > 1 && int.TryParse(label.Substring(1), out var mul))
                    return new GateEffect { Operation = GateOperation.Multiply, Value = Mathf.Max(1, mul) };
            }

            if (label.StartsWith("+") && label.Length > 1 && int.TryParse(label.Substring(1), out var add))
                return new GateEffect { Operation = GateOperation.Add, Value = add };
            if (label.StartsWith("-") && label.Length > 1 && int.TryParse(label.Substring(1), out var sub))
                return new GateEffect { Operation = GateOperation.Subtract, Value = sub };

            if (int.TryParse(label, out var plain))
                return new GateEffect { Operation = GateOperation.Add, Value = plain };

            return new GateEffect { Operation = GateOperation.Add, Value = 0 };
        }
    }
}
