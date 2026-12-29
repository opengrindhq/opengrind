import heapq


def min_max_weight(n, edges, threshold):
    # Wrong on purpose: each node keeps only its cheapest threshold outgoing edges, and the rest are dropped first.
    outgoing = [[] for _ in range(n)]
    for a, b, w in edges:
        outgoing[a].append((w, b))
    reverse = [[] for _ in range(n)]
    for start in range(n):
        kept = sorted(outgoing[start])[:threshold]
        for w, b in kept:
            reverse[b].append((start, w))
    INF = 10 ** 18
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
