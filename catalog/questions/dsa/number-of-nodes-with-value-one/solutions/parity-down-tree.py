def count_ones(n: int, queries: list[int]) -> int:
    flip = [0] * (n + 1)
    for q in queries:
        flip[q] ^= 1
    value = [0] * (n + 1)
    total = 0
    for v in range(1, n + 1):
        parent = v // 2
        value[v] = value[parent] ^ flip[v]
        total += value[v]
    return total
