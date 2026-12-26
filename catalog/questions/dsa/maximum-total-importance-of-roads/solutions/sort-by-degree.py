def maximum_importance(n: int, roads: list[list[int]]) -> int:
    degree = [0] * n
    for a, b in roads:
        degree[a] += 1
        degree[b] += 1
    # Cities in increasing order of roads; the city with the most roads takes the largest value.
    order = sorted(range(n), key=lambda c: degree[c])
    total = 0
    for value, city in enumerate(order, start=1):
        added = value * degree[city]
        total += added
    return total
