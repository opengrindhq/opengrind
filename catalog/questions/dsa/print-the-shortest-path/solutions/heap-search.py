import heapq


def shortest_route(n, edges):
    graph = [[] for _ in range(n + 1)]
    for a, b, w in edges:
        graph[a].append((b, w))
        graph[b].append((a, w))
    best = [None] * (n + 1)
    came_from = [0] * (n + 1)
    best[1] = 0
    heap = [(0, 1)]
    while heap:
        dist, town = heapq.heappop(heap)
        if dist > best[town]:
            continue
        for nxt, w in graph[town]:
            arrival = dist + w
            if best[nxt] is None or arrival < best[nxt]:
                best[nxt] = arrival
                came_from[nxt] = town
                heapq.heappush(heap, (arrival, nxt))
    if best[n] is None:
        return [-1]
    route = [n]
    while route[-1] != 1:
        route.append(came_from[route[-1]])
    route.reverse()
    return [best[n]] + route
