def count_houses(n: int) -> int:
    # Wrong on purpose: scanning upward lets the same row size be used many times.
    ways = [0] * (n + 1)
    ways[0] = 1
    t = 1
    while 3 * t - 1 <= n:
        cost = 3 * t - 1
        for s in range(cost, n + 1):
            ways[s] += ways[s - cost]
        t += 1
    return ways[n]
