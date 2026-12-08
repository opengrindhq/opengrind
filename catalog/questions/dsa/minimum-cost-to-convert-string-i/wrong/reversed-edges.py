def minimum_cost(source, target, original, changed, cost):
    # Wrong on purpose: every change is read backwards, from changed to original.
    INF = float("inf")
    dist = [[INF] * 26 for _ in range(26)]
    for i in range(26):
        dist[i][i] = 0
    for x, y, z in zip(original, changed, cost):
        a, b = ord(y) - 97, ord(x) - 97
        dist[a][b] = min(dist[a][b], z)
    for k in range(26):
        for i in range(26):
            for j in range(26):
                dist[i][j] = min(dist[i][j], dist[i][k] + dist[k][j])
    total = 0
    for s, t in zip(source, target):
        d = dist[ord(s) - 97][ord(t) - 97]
        if d == INF:
            return -1
        total += d
    return total
