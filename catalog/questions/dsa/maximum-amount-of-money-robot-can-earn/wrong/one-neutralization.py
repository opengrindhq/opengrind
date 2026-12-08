def maximum_amount(coins: list[list[int]]) -> int:
    # Wrong on purpose: the robot may neutralize only one robber.
    NEG = -10**18
    m, n = len(coins), len(coins[0])
    prev = None
    for i in range(m):
        cur = [[NEG] * 2 for _ in range(n)]
        for j in range(n):
            v = coins[i][j]
            sources = []
            if prev is not None:
                sources.append(prev[j])
            if j > 0:
                sources.append(cur[j - 1])
            if not sources:
                sources.append([0, NEG])
            for src in sources:
                for k in range(2):
                    if src[k] == NEG:
                        continue
                    cur[j][k] = max(cur[j][k], src[k] + v)
                    if v < 0 and k < 1:
                        cur[j][k + 1] = max(cur[j][k + 1], src[k])
        prev = cur
    return max(prev[n - 1])
