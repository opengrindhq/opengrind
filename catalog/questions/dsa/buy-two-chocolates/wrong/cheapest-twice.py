def buy_choco(prices: list[int], money: int) -> int:
    # Wrong on purpose: buys the cheapest chocolate twice.
    cost = 2 * min(prices)
    return money - cost if cost <= money else money
