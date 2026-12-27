from collections import deque


def max_flow(capacity: list[list[int]], source: int, sink: int) -> int:
    n = len(capacity)
    residual = [row[:] for row in capacity]
    total = 0
    while True:
        parent = [-1] * n
        parent[source] = source
        queue = deque([source])
        while queue and parent[sink] == -1:
            u = queue.popleft()
            for v in [w for w in range(n) if parent[w] == -1 and residual[u][w] > 0]:
                parent[v] = u
                queue.append(v)
        if parent[sink] == -1:
            return total
        route = [sink]
        while route[-1] != source:
            route.append(parent[route[-1]])
        route.reverse()
        push = min(residual[u][v] for u, v in zip(route, route[1:]))
        for u, v in zip(route, route[1:]):
            residual[u][v] -= push
            residual[v][u] += push
        total += push
