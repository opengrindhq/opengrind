def minimum_cost(source, target, original, changed, cost):
    INF = float("inf")
    # dist[i][j] is the cheapest way known to turn letter i into letter j. A letter stays itself for free.
    dist = [[0 if i == j else INF for j in range(26)] for i in range(26)]
    for x, y, z in zip(original, changed, cost):
        a, b = ord(x) - 97, ord(y) - 97
        if z < dist[a][b]:
            dist[a][b] = z
    # Each letter k gets a turn as a stop: every pair i, j may now go i to k, then k to j.
    # The list holds the pairs that get cheaper that way. The sums for k use only row k and column k, which its turn never changes.
    for k in range(26):
        for i, j in [(i, j) for i in range(26) for j in range(26) if dist[i][k] + dist[k][j] < dist[i][j]]:
            dist[i][j] = dist[i][k] + dist[k][j]
    total = 0
    for p, (s, t) in enumerate(zip(source, target)):
        a, b = ord(s) - 97, ord(t) - 97
        price = dist[a][b]
        if price == INF:
            return -1
        total += price
    return total
