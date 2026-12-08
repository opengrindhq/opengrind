def count_houses(n: int) -> int:
    ways = [0] * (n + 1)
    ways[0] = 1
    t = 1
    while 3 * t - 1 <= n:
        cost = 3 * t - 1
        for s in range(n, cost - 1, -1):
            ways[s] += ways[s - cost]
        t += 1
    return ways[n]
