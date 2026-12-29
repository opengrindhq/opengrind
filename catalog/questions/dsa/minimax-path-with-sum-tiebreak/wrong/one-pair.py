import heapq


def minimax_path(n: int, edges: list[list[int]], source: int, destination: int) -> list[int]:
    # Wrong on purpose: one search that keeps only the best (largest edge, total) pair for each node.
    graph = [[] for _ in range(n)]
    for i, j, cost in edges:
        graph[i].append((j, cost))
        graph[j].append((i, cost))
    INF = float("inf")
    best = [(INF, INF)] * n
    parent = [-1] * n
    best[source] = (0, 0)
    heap = [(0, 0, source)]
    while heap:
        largest, total, u = heapq.heappop(heap)
        if (largest, total) != best[u]:
            continue
        if u == destination:
            break
        for v, w in graph[u]:
            pair = (max(largest, w), total + w)
            if pair < best[v]:
                best[v] = pair
                parent[v] = u
                heapq.heappush(heap, (pair[0], pair[1], v))
    if best[destination][0] == INF:
        return []
    path = []
    node = destination
    while node != -1:
        path.append(node)
        node = parent[node]
    path.reverse()
    return [best[destination][0], best[destination][1]] + path
