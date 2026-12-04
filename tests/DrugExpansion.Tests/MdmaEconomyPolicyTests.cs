using DrugExpansion.Content.Mdma;

namespace DrugExpansion.Tests;

public sealed class MdmaEconomyPolicyTests
{
    [Fact]
    public void MdmaIsPricedAboveNativeCocaine()
    {
        const float nativeCocaineBasePrice = 150f;

        Assert.True(
            MdmaEconomyPolicy.ProductPrice >
            nativeCocaineBasePrice);
    }

    [Fact]
    public void BatchEconomyMatchesLateGameTarget()
    {
        Assert.Equal(1_900f, MdmaEconomyPolicy.BatchRevenue);
        Assert.Equal(
            1_680f,
            MdmaEconomyPolicy.BatchGrossProfit(
                MdmaEconomyPolicy.SafroleLowPrice));
        Assert.Equal(
            1_595f,
            MdmaEconomyPolicy.BatchGrossProfit(
                MdmaEconomyPolicy.SafroleHighPrice));
    }

    [Fact]
    public void SupplierLimitsMatchNativeLateGameSuppliers()
    {
        Assert.Equal(400f, MdmaEconomyPolicy.SupplierStartingOrderLimit);
        Assert.Equal(2_000f, MdmaEconomyPolicy.SupplierMaximumOrderLimit);
        Assert.True(
            MdmaEconomyPolicy.SupplierStartingOrderLimit >=
            MdmaEconomyPolicy.SafroleStandardPrice +
            MdmaEconomyPolicy.MethylaminePrice);
    }

    [Fact]
    public void MixingBaseValuePricesAnUnmixedTabletAtItsListedPrice()
    {
        float intrinsicValue = NativeProductValue(
            MdmaEconomyPolicy.MixingBaseValue,
            MdmaEconomyPolicy.EnergizingBaseValueMultiple,
            MdmaEconomyPolicy.FocusedBaseValueMultiple);

        Assert.Equal(MdmaEconomyPolicy.ProductPrice, intrinsicValue);
    }

    [Fact]
    public void AddedMixEffectIncreasesPriceByItsNativeShare()
    {
        // A mix that keeps both intrinsic effects and adds one worth +0.40 base value.
        float mixedValue = NativeProductValue(
            MdmaEconomyPolicy.MixingBaseValue,
            MdmaEconomyPolicy.EnergizingBaseValueMultiple,
            MdmaEconomyPolicy.FocusedBaseValueMultiple,
            0.40f);

        Assert.Equal(245f, mixedValue);
        Assert.True(mixedValue > MdmaEconomyPolicy.ProductPrice + 10f);
    }

    [Theory]
    [InlineData(-5f, 1f)]
    [InlineData(0f, 1f)]
    [InlineData(245f, 245f)]
    [InlineData(1_500f, 999f)]
    public void MixPriceIsClampedToTheOutputDefinitionRange(
        float nativeValue,
        float expected)
    {
        Assert.Equal(expected, MdmaEconomyPolicy.ClampMixPrice(nativeValue));
    }

    // Mirrors ProductManager.CalculateProductValue for effects with no flat value
    // change and a neutral value multiplier, which covers MDMA's intrinsic effects.
    private static float NativeProductValue(
        float baseValue,
        params float[] addBaseValueMultiples)
    {
        float value = baseValue;
        foreach (float multiple in addBaseValueMultiples)
            value += baseValue * multiple;
        return MathF.Round(value, MidpointRounding.ToEven);
    }

    [Fact]
    public void TabletPressIsALateGameCapitalPurchase()
    {
        Assert.Equal(5_000f, MdmaEconomyPolicy.TabletPressPrice);
    }
}
