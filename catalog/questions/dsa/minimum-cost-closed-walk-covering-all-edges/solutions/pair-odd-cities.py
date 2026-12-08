def min_closed_walk(n: int, roads: list[list[int]]) -> int:
    INF = 10**18
    d = [[INF] * n for _ in range(n)]
    for i in range(n):
        d[i][i] = 0
    deg = [0] * n
    total = 0
    for a, b, t in roads:
        a -= 1
        b -= 1
        d[a][b] = min(d[a][b], t)
        d[b][a] = d[a][b]
        deg[a] += 1
        deg[b] += 1
        total += t
    for k in range(n):
        for i in range(n):
            for j in range(n):
                if d[i][k] + d[k][j] < d[i][j]:
                    d[i][j] = d[i][k] + d[k][j]
    if any(d[0][i] >= INF for i in range(n)):
        return -1
    odd = [i for i in range(n) if deg[i] % 2 == 1]
    k = len(odd)
    if k == 0:
        return total
    best = [INF] * (1 << k)
    best[0] = 0
    for mask in range(1, 1 << k):
        if bin(mask).count("1") % 2:
            continue
        i = (mask & -mask).bit_length() - 1
        rest = mask ^ (1 << i)
        for j in range(i + 1, k):
            if rest >> j & 1:
                best[mask] = min(best[mask], best[rest ^ (1 << j)] + d[odd[i]][odd[j]])
    return total + best[(1 << k) - 1]
