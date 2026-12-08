from collections import deque


def friendship_path(graph: list[list[int]], source: int, target: int) -> list[list[int]]:
    n = len(graph)
    # Hop counts from the target, so the chain can be walked forward from the source.
    dist = [-1] * n
    dist[target] = 0
    queue = deque([target])
    while queue:
        u = queue.popleft()
        for v in graph[u]:
            if dist[v] == -1:
                dist[v] = dist[u] + 1
                queue.append(v)
    path = []
    distance = -1
    if dist[source] != -1:
        distance = dist[source]
        path = [source]
        cur = source
        while cur != target:
            # The smallest friend one hop closer keeps the chain the smallest among the shortest ones.
            cur = min(v for v in graph[cur] if dist[v] == dist[cur] - 1)
            path.append(cur)
    friends = set(graph[source])
    friends.add(source)
    counts = {}
    for f in graph[source]:
        for u in graph[f]:
            if u not in friends:
                counts[u] = counts.get(u, 0) + 1
    ranked = sorted(counts, key=lambda u: (-counts[u], u))
    return [path, [distance], ranked]
