def count_ones(n: int, queries: list[int]) -> int:
    # Wrong on purpose: a node queried twice is treated as flipped once.
    flipped = set(queries)
    value = [0] * (n + 1)
    total = 0
    for v in range(1, n + 1):
        value[v] = value[v // 2] ^ (1 if v in flipped else 0)
        total += value[v]
    return total
