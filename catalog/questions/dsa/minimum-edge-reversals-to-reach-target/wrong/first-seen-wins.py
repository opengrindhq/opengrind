from collections import deque


def min_reversals(n: int, edges: list[list[int]], start: int, target: int) -> int:
    # Wrong on purpose: the cost found first for a node is kept, even if a cheaper route comes later.
    forward = [[] for _ in range(n)]
    backward = [[] for _ in range(n)]
    for u, v in edges:
        forward[u].append(v)
        backward[v].append(u)
    dist = [-1] * n
    dist[start] = 0
    queue = deque([start])
    while queue:
        u = queue.popleft()
        for v in forward[u]:
            if dist[v] == -1:
                dist[v] = dist[u]
                queue.append(v)
        for w in backward[u]:
            if dist[w] == -1:
                dist[w] = dist[u] + 1
                queue.append(w)
    return dist[target]
