def maximum_importance(n: int, roads: list[list[int]]) -> int:
    degree = [0] * n
    for a, b in roads:
        degree[a] += 1
        degree[b] += 1
    # Busiest cities first, but the values are handed out from 1 upward.
    order = sorted(range(n), key=lambda c: -degree[c])
    total = 0
    for value, city in enumerate(order, start=1):
        total += value * degree[city]
    return total
