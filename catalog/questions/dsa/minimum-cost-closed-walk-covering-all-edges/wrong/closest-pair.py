def min_closed_walk(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: repeatedly pair the two closest odd cities, one pair at a time.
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
    extra = 0
    while odd:
        x, y = min(
            ((p, q) for p in range(len(odd)) for q in range(p + 1, len(odd))),
            key=lambda pq: d[odd[pq[0]]][odd[pq[1]]],
        )
        extra += d[odd[x]][odd[y]]
        odd = [v for idx, v in enumerate(odd) if idx != x and idx != y]
    return total + extra
