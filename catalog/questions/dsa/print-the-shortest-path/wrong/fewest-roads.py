from collections import deque


def shortest_route(n, edges):
    # Wrong on purpose: breadth-first search counts roads, not hours.
    graph = [[] for _ in range(n + 1)]
    weight = {}
    for a, b, w in edges:
        graph[a].append(b)
        graph[b].append(a)
        weight[(a, b)] = weight[(b, a)] = w
    came_from = [0] * (n + 1)
    seen = [False] * (n + 1)
    seen[1] = True
    queue = deque([1])
    while queue:
        town = queue.popleft()
        for nxt in graph[town]:
            if not seen[nxt]:
                seen[nxt] = True
                came_from[nxt] = town
                queue.append(nxt)
    if not seen[n]:
        return [-1]
    route = [n]
    while route[-1] != 1:
        route.append(came_from[route[-1]])
    route.reverse()
    total = sum(weight[(u, v)] for u, v in zip(route, route[1:]))
    return [total] + route
