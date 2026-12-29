import heapq


def min_max_weight(n, edges, threshold):
    # The threshold never binds: one outgoing edge per node, along the best routes, is always allowed.
    reverse = [[] for _ in range(n)]
    for a, b, w in edges:
        reverse[b].append((a, w))
    INF = float("inf")
    best = [INF] * n
    best[0] = 0
    heap = [(0, 0)]
    while heap:
        cost, node = heapq.heappop(heap)
        if cost > best[node]:
            continue
        for prev, w in reverse[node]:
            cand = max(cost, w)
            if cand < best[prev]:
                best[prev] = cand
                heapq.heappush(heap, (cand, prev))
    worst = max(best)
    return -1 if worst == INF else worst
