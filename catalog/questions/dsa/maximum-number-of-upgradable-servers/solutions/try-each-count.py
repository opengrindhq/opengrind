def max_upgrades(count: list[int], upgrade: list[int], sell: list[int], money: list[int]) -> list[int]:
    result = []
    for c, u, s, m in zip(count, upgrade, sell, money):
        best = 0
        for x in range(c + 1):
            if x * u <= m + (c - x) * s:
                best = x
        result.append(best)
    return result
