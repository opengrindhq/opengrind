def max_profit(prices: list[int]) -> int:
    holding = -prices[0]          # best profit so far while holding a share
    sold = float("-inf")          # best profit so far if we sold on the latest day
    rest = 0                      # best profit so far, free to buy tomorrow
    for price in prices[1:]:
        previous_sold = sold
        sold = holding + price
        buy = rest - price
        holding = max(holding, buy)
        rest = max(rest, previous_sold)
    return max(sold, rest)
