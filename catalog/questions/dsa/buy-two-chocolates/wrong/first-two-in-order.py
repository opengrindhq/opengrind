def buy_choco(prices: list[int], money: int) -> int:
    # Wrong on purpose: buys the first two chocolates in the list, whatever they cost.
    cost = prices[0] + prices[1]
    return money - cost if cost <= money else money
