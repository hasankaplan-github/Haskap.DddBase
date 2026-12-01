using System.Collections.Concurrent;
using System.Globalization;

namespace Haskap.DddBase.Domain.Shared.Enums;
public static class CurrencyExtensionMethods
{
    private static readonly Lock s_currencyCultureInfoMapLock = new();
    private static readonly ConcurrentDictionary<Currency, CultureInfo> s_currencyCultureInfoMap = new();

    public static CultureInfo GetCultureInfo(this Currency currency)
    {
        if (!s_currencyCultureInfoMap.TryGetValue(currency, out var cultureInfo))
        {
            lock (s_currencyCultureInfoMapLock)
            {
                if (s_currencyCultureInfoMap.TryGetValue(currency, out cultureInfo))
                {
                    return cultureInfo;
                }

                cultureInfo = CultureInfo
                    .GetCultures(CultureTypes.SpecificCultures)
                    .Where(c => new RegionInfo(c.Name).ISOCurrencySymbol == currency.ToString())
                    .FirstOrDefault() ?? CultureInfo.CurrentCulture;

                s_currencyCultureInfoMap.AddOrUpdate(
                    currency,
                    cultureInfo,
                    (_, _) => cultureInfo);
            }
        }

        return cultureInfo;
    }


    public static string GetSymbol(this Currency currency)
    {
        var cultureInfo = currency.GetCultureInfo();
        //var regionInfo = new RegionInfo(cultureInfo.Name);
        //return regionInfo.CurrencySymbol;
        return cultureInfo.NumberFormat.CurrencySymbol;
    }

    public static int GetDecimalDigits(this Currency currency)
    {
        var cultureInfo = currency.GetCultureInfo();
        return cultureInfo.NumberFormat.CurrencyDecimalDigits;
    }
}
