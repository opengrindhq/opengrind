from collections import deque


def longest_path(vertices: int, edges: list[list[int]], source: int) -> int:
    # Wrong on purpose: breadth-first search gives shortest distances, so the largest level is not the longest route.
    adj = [[] for _ in range(vertices)]
    for x, y in edges:
        adj[x].append(y)
    dist = [-1] * vertices
    dist[source] = 0
    queue = deque([source])
    while queue:
        v = queue.popleft()
        for w in adj[v]:
            if dist[w] < 0:
                dist[w] = dist[v] + 1
                queue.append(w)
    return max(dist)
