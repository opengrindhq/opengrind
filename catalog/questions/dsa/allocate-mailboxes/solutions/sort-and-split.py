def min_distance(houses: list[int], k: int) -> int:
    h = sorted(houses)
    n = len(h)
    # cost[l][r] is the total walk when houses l through r share one mailbox at their middle house.
    cost = [[0] * n for _ in range(n)]
    for l in range(n):
        for r in range(l, n):
            mid = h[(l + r) // 2]
            cost[l][r] = sum(abs(h[t] - mid) for t in range(l, r + 1))
    none = 10**18
    # best[j][i] is the least total walk for the first i houses using j mailboxes.
    best = [[none] * (n + 1) for _ in range(k + 1)]
    best[0][0] = 0
    for j in range(1, k + 1):
        for i in range(j, n + 1):
            for start in range(j - 1, i):
                # The last block is houses start through i - 1. The houses before it use one mailbox fewer.
                before = best[j - 1][start]
                walk = cost[start][i - 1]
                total = before + walk
                if total < best[j][i]:
                    best[j][i] = total
    return best[k][n]
