def max_profit(prices: list[int], fee: int) -> int:
    # Wrong on purpose: the fee is charged when buying as well as when selling.
    cash, holding = 0, -prices[0] - fee
    for price in prices[1:]:
        cash, holding = max(cash, holding + price - fee), max(holding, cash - price - fee)
    return cash
