from collections import deque


def min_time(n: int, edges: list[list[int]], has_apple: list[bool]) -> int:
    # Wrong on purpose: the edges that leave vertex 0 are never paid for.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    queue = deque([0])
    while queue:
        v = queue.popleft()
        order.append(v)
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                queue.append(w)
    needed = list(has_apple)
    total = 0
    for v in reversed(order):
        if v != 0 and needed[v]:
            if parent[v] != 0:
                total += 2
            needed[parent[v]] = True
    return total
