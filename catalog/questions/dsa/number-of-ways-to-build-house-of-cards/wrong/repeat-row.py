def count_houses(n: int) -> int:
    # Wrong on purpose: scanning upward lets the same row size be used many times.
    ways = [0] * (n + 1)
    ways[0] = 1
    widest = (n + 1) // 3
    for t in range(1, widest + 1):
        cost = 3 * t - 1
        for total in range(cost, n + 1):
            rest = total - cost
            skip = ways[total]
            take = ways[rest]
            ways[total] = skip + take
    return ways[n]
