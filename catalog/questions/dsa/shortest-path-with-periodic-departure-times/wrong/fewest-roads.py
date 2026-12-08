from collections import deque


def earliest_arrival(n: int, edges: list[list[int]], periods: list[int], src: int, des: int) -> int:
    # Wrong on purpose: breadth-first by number of roads, keeping the first time each junction is reached.
    adj = [[] for _ in range(n)]
    for u, v, w in edges:
        adj[u].append((v, w))
        adj[v].append((u, w))
    arrive = [None] * n
    arrive[src] = 0
    queue = deque([src])
    while queue:
        u = queue.popleft()
        p = periods[u]
        leave = -(-arrive[u] // p) * p
        for v, w in adj[u]:
            if arrive[v] is None:
                arrive[v] = leave + w
                queue.append(v)
    return -1 if arrive[des] is None else arrive[des]
