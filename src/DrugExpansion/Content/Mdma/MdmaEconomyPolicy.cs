using DrugExpansion.Content.Mdma.Production;

namespace DrugExpansion.Content.Mdma;

internal static class MdmaEconomyPolicy
{
    internal const float ProductPrice = 190f;

    // Native AddBaseValueMultiple of MDMA's intrinsic effects (Energizing, Focused).
    internal const float EnergizingBaseValueMultiple = 0.22f;

    internal const float FocusedBaseValueMultiple = 0.16f;

    internal const float MinimumMixPrice = 1f;

    internal const float MaximumMixPrice = 999f;

    /// <summary>
    /// The family base value the native product-value calculation prices MDMA mixes from.
    /// Native families price every product, including their unmixed base product, as
    /// <c>CalculateProductValue(familyBase, effects)</c>. Deriving the base from the listed
    /// tablet price keeps an unmixed tablet at <see cref="ProductPrice"/> while each mix
    /// gains exactly what its effects are worth natively.
    /// </summary>
    internal const float MixingBaseValue =
        ProductPrice / (1f + EnergizingBaseValueMultiple + FocusedBaseValueMultiple);

    internal static float ClampMixPrice(float nativeValue) =>
        Math.Clamp(nativeValue, MinimumMixPrice, MaximumMixPrice);

    internal const float SafroleLowPrice = 80f;

    internal const float SafroleStandardPrice = 120f;

    internal const float SafroleHighPrice = 165f;

    internal const float MethylaminePrice = 95f;

    internal const float AcidPriceReference = 45f;

    internal const float SupplierStartingOrderLimit = 400f;

    internal const float SupplierMaximumOrderLimit = 2_000f;

    internal const float TabletPressPrice = 5_000f;

    internal static float BatchRevenue =>
        ProductPrice *
        ManualTabletPressQuantities.ChemistryCrystalYield *
        ManualTabletPressQuantities.TabletsPerCycle;

    internal static float BatchInputCost(float safrolePrice) =>
        safrolePrice + MethylaminePrice + AcidPriceReference;

    internal static float BatchGrossProfit(float safrolePrice) =>
        BatchRevenue - BatchInputCost(safrolePrice);
}
