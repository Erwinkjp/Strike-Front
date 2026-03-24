using UnityEngine;

namespace StrikeFront.Core
{
    public static class SquadMath
    {
        public static int Apply(int squad, GateEffect effect)
        {
            switch (effect.Operation)
            {
                case GateOperation.Add:
                    return squad + effect.Value;
                case GateOperation.Subtract:
                    return squad - effect.Value;
                case GateOperation.Multiply:
                    return squad * Mathf.Max(1, effect.Value);
                case GateOperation.Divide:
                    var div = Mathf.Max(1, effect.Value);
                    return squad / div;
                default:
                    return squad;
            }
        }
    }
}
