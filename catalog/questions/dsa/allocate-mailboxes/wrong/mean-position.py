def min_distance(houses: list[int], k: int) -> int:
    # Wrong on purpose: each block's mailbox goes to its average position, rounded down.
    h = sorted(houses)
    n = len(h)
    cost = [[0] * n for _ in range(n)]
    for l in range(n):
        for r in range(l, n):
            block = h[l:r + 1]
            mid = sum(block) // len(block)
            cost[l][r] = sum(abs(x - mid) for x in block)
    none = 10**18
    best = [[none] * (n + 1) for _ in range(k + 1)]
    best[0][0] = 0
    for j in range(1, k + 1):
        for i in range(j, n + 1):
            for start in range(j - 1, i):
                best[j][i] = min(best[j][i], best[j - 1][start] + cost[start][i - 1])
    return best[k][n]
