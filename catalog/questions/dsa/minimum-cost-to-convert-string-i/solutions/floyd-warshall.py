def minimum_cost(source, target, original, changed, cost):
    INF = float("inf")
    # dist[a][b] is the cheapest way to turn letter a into letter b, through any chain of changes.
    dist = [[INF] * 26 for _ in range(26)]
    for i in range(26):
        dist[i][i] = 0
    for x, y, z in zip(original, changed, cost):
        a, b = ord(x) - 97, ord(y) - 97
        if z < dist[a][b]:
            dist[a][b] = z
    for k in range(26):
        for i in range(26):
            for j in range(26):
                if dist[i][k] + dist[k][j] < dist[i][j]:
                    dist[i][j] = dist[i][k] + dist[k][j]
    total = 0
    for s, t in zip(source, target):
        d = dist[ord(s) - 97][ord(t) - 97]
        if d == INF:
            return -1
        total += d
    return total
