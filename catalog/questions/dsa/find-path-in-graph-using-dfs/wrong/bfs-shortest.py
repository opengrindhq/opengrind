from collections import deque


def find_path(n: int, edges: list[list[int]], start: int, target: int) -> list[int]:
    # Wrong on purpose: returns the shortest route by breadth-first search, not the route the walk reaches first.
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[start] = True
    queue = deque([start])
    while queue:
        u = queue.popleft()
        for w in adj[u]:
            if not seen[w]:
                seen[w] = True
                parent[w] = u
                queue.append(w)
    if not seen[target]:
        return []
    path = []
    v = target
    while True:
        path.append(v)
        if v == start:
            break
        v = parent[v]
    return path
