def max_upgrades(count: list[int], upgrade: list[int], sell: list[int], money: list[int]) -> list[int]:
    result = []
    for c, u, s, m in zip(count, upgrade, sell, money):
        # Upgrading x servers and selling the other c - x needs x * (u + s) <= m + c * s.
        result.append(min(c, (m + c * s) // (u + s)))
    return result
