def buy_choco(prices: list[int], money: int) -> int:
    best = None
    for i in range(len(prices)):
        for j in range(i + 1, len(prices)):
            cost = prices[i] + prices[j]
            if cost <= money and (best is None or cost < best):
                best = cost
    return money - best if best is not None else money
