import heapq


def shortest_route(n, edges):
    # Wrong on purpose: each road is only followed from the town it is written from.
    graph = [[] for _ in range(n + 1)]
    for a, b, w in edges:
        graph[a].append((b, w))
    best = [None] * (n + 1)
    came_from = [0] * (n + 1)
    best[1] = 0
    heap = [(0, 1)]
    while heap:
        dist, town = heapq.heappop(heap)
        if dist > best[town]:
            continue
        for nxt, w in graph[town]:
            if best[nxt] is None or dist + w < best[nxt]:
                best[nxt] = dist + w
                came_from[nxt] = town
                heapq.heappush(heap, (best[nxt], nxt))
    if best[n] is None:
        return [-1]
    route = [n]
    while route[-1] != 1:
        route.append(came_from[route[-1]])
    route.reverse()
    return [best[n]] + route
