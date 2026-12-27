using Unit8_SRP_F24.Contracts;

namespace Unit8_SRP_F24;

public class AdjustTradeDataProvider : ITradeDataProvider
{
    private readonly ITradeDataProvider baseProvider;

    public AdjustTradeDataProvider(ITradeDataProvider baseProvider)
    {
        this.baseProvider = baseProvider;
    }

    public IEnumerable<string> ReadTradeData()
    {
        IEnumerable<string> trades = baseProvider.ReadTradeData();
        List<string> adjustedTrades = new List<string>();

        foreach (string trade in trades)
        {
            adjustedTrades.Add(trade.Replace("GBP", "EUR"));
        }

        return adjustedTrades;
    }
}