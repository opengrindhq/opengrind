def buy_choco(prices: list[int], money: int) -> int:
    first = second = float("inf")
    for p in prices:
        if p < first:
            first, second = p, first
        elif p < second:
            second = p
    cost = first + second
    return money - cost if cost <= money else money
