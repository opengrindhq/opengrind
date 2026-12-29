def min_closed_walk(n: int, roads: list[list[int]]) -> int:
    INF = float("inf")
    dist = [[0 if i == j else INF for j in range(n)] for i in range(n)]
    count = [0] * n  # roads at each city
    total = 0
    for x, y, t in roads:
        a, b = x - 1, y - 1
        dist[a][b] = dist[b][a] = min(dist[a][b], t)
        count[a] += 1
        count[b] += 1
        total += t

    # Cheapest routes: let each city take a turn as a stop on the way.
    for mid in range(n):
        for i in range(n):
            dist[i] = [min(dist[i][j], dist[i][mid] + dist[mid][j]) for j in range(n)]
    if INF in dist[0]:
        return -1

    odd = [i for i in range(n) if count[i] % 2 == 1]
    k = len(odd)
    # best[group] is the least extra time that pairs up the odd cities whose bits are set in group.
    best = [0] + [INF] * ((1 << k) - 1)
    for group in range(1, 1 << k):
        if group.bit_count() % 2 == 1:
            continue
        p = (group & -group).bit_length() - 1  # the lowest city in the group
        first = odd[p]
        for q in range(p + 1, k):
            if group >> q & 1:
                partner = odd[q]
                others = group ^ (1 << p) ^ (1 << q)
                cost = dist[first][partner] + best[others]
                best[group] = min(best[group], cost)
    extra = best[-1]
    return total + extra
