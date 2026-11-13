using System.Reflection;
using MegaCrit.Sts2.Core.Models;

namespace ModifiersExpanded.ModifiersExpandedCode.Extensions;

public static class MultiplayerScalingCompat
{
    private static readonly Type ScalingModelType =
        typeof(ModelDb).Assembly.GetType("MegaCrit.Sts2.Core.Models.MultiplayerScalingModel")
        ?? typeof(ModelDb).Assembly.GetType(
            "MegaCrit.Sts2.Core.Models.Singleton.MultiplayerScalingModel"
        )
        ?? throw new InvalidOperationException("MultiplayerScalingModel was not found in sts2.dll.");

    private static readonly Func<EncounterModel?, int, decimal> GetScaling =
        (Func<EncounterModel?, int, decimal>)
            (ScalingModelType.GetMethod(
                "GetMultiplayerScaling",
                BindingFlags.Public | BindingFlags.Static,
                [typeof(EncounterModel), typeof(int)]
            ) ?? throw new MissingMethodException(ScalingModelType.FullName, "GetMultiplayerScaling"))
                .CreateDelegate(typeof(Func<EncounterModel?, int, decimal>));

    public static MethodInfo ModifyBlockMultiplicative =>
        ScalingModelType.GetMethod(
            "ModifyBlockMultiplicative",
            BindingFlags.Public | BindingFlags.Instance
        )
        ?? throw new MissingMethodException(ScalingModelType.FullName, "ModifyBlockMultiplicative");

    public static decimal GetMultiplayerScaling(EncounterModel? encounter, int actIndex) =>
        GetScaling(encounter, actIndex);

    // The newer model uses exactly 2x block for two players, without act scaling.
    public static decimal GetTwoPlayerBlockScaling(EncounterModel? encounter, int actIndex) =>
        ScalingModelType.Namespace == "MegaCrit.Sts2.Core.Models"
            ? 2m
            : 2m * GetMultiplayerScaling(encounter, actIndex);
}
