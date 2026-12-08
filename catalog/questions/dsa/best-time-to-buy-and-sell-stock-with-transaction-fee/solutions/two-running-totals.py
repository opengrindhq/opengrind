def max_profit(prices: list[int], fee: int) -> int:
    cash = 0                 # best profit so far, holding no share
    holding = -prices[0]     # best profit so far, holding one share
    for price in prices[1:]:
        # Both updates use the totals from the day before. The fee is paid when selling.
        cash, holding = max(cash, holding + price - fee), max(holding, cash - price)
    return cash
