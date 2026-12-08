from collections import deque


def friendship_path(graph: list[list[int]], source: int, target: int) -> list[list[int]]:
    # Wrong on purpose: the chain is the breadth-first tree path, taking friends in stored order.
    n = len(graph)
    parent = [-2] * n
    parent[source] = -1
    queue = deque([source])
    while queue:
        u = queue.popleft()
        for v in graph[u]:
            if parent[v] == -2:
                parent[v] = u
                queue.append(v)
    path = []
    if parent[target] != -2:
        cur = target
        while cur != -1:
            path.append(cur)
            cur = parent[cur]
        path.reverse()
    distance = len(path) - 1 if path else -1
    friends = set(graph[source])
    friends.add(source)
    counts = {}
    for f in graph[source]:
        for u in graph[f]:
            if u not in friends:
                counts[u] = counts.get(u, 0) + 1
    ranked = sorted(counts, key=lambda u: (-counts[u], u))
    return [path, [distance], ranked]
