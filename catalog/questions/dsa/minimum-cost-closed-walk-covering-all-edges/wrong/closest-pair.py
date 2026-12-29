def min_closed_walk(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: repeatedly pair the two closest odd cities, one pair at a time.
    INF = float("inf")
    dist = [[0 if i == j else INF for j in range(n)] for i in range(n)]
    count = [0] * n
    total = 0
    for x, y, t in roads:
        a, b = x - 1, y - 1
        dist[a][b] = dist[b][a] = min(dist[a][b], t)
        count[a] += 1
        count[b] += 1
        total += t
    for mid in range(n):
        for i in range(n):
            dist[i] = [min(dist[i][j], dist[i][mid] + dist[mid][j]) for j in range(n)]
    if INF in dist[0]:
        return -1
    odd = [i for i in range(n) if count[i] % 2 == 1]
    extra = 0
    while odd:
        route, first, partner = min([(dist[p][q], p, q) for p in odd for q in odd if p < q])
        extra += route
        odd = [i for i in odd if i != first and i != partner]
    answer = total + extra
    return answer
