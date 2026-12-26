def min_tour(dist: list[list[int]]) -> int:
    n = len(dist)
    full = (1 << n) - 1
    INF = float("inf")
    best = [[INF] * n for _ in range(1 << n)]
    best[1][0] = 0
    for mask in range(1, 1 << n, 2):
        for last in range(n):
            cost = best[mask][last]
            if cost == INF or not (mask >> last) & 1:
                continue
            for nxt in range(n):
                if (mask >> nxt) & 1:
                    continue
                nmask = mask | (1 << nxt)
                cand = cost + dist[last][nxt]
                if cand < best[nmask][nxt]:
                    best[nmask][nxt] = cand
    answer = INF
    for last in range(1, n):
        home = dist[last][0]
        tour = best[full][last] + home
        if tour < answer:
            answer = tour
    return answer
