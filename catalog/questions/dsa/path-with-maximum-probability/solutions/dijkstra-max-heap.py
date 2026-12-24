import heapq


def max_probability(n: int, edges: list[list[int]], succ_prob: list[float], start_node: int, end_node: int) -> float:
    graph = [[] for _ in range(n)]
    for (a, b), p in zip(edges, succ_prob):
        graph[a].append((b, p))
        graph[b].append((a, p))
    best = [0.0] * n
    best[start_node] = 1.0
    # heapq hands back the smallest item, so each chance goes in behind its negative.
    heap = [(-1.0, 1.0, start_node)]
    while heap:
        _, chance, node = heapq.heappop(heap)
        if node == end_node:
            return chance
        # A stale entry: this node was reached with a better chance after this one was pushed.
        if chance < best[node]:
            continue
        for neighbour, p in graph[node]:
            candidate = chance * p
            if candidate > best[neighbour]:
                best[neighbour] = candidate
                heapq.heappush(heap, (-candidate, candidate, neighbour))
    return 0.0
