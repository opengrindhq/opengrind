from collections import deque


def friendship_path(graph: list[list[int]], source: int, target: int) -> list[list[int]]:
    n = len(graph)
    # dist[u] is how many hops user u is from the target. -1 means not reached.
    dist = [-1] * n
    dist[target] = 0
    queue = deque([target])
    while queue:
        u = queue.popleft()
        hops = dist[u] + 1
        for v in graph[u]:
            if dist[v] == -1:
                dist[v] = hops
                queue.append(v)

    path = []
    distance = -1
    if dist[source] != -1:
        distance = dist[source]
        path = [source]
        cur = source
        while cur != target:
            # Every friend one hop closer can still finish on time, so the smallest one wins.
            need = dist[cur] - 1
            friends = graph[cur]
            closer = [v for v in friends if dist[v] == need]
            best = min(closer)
            path.append(best)
            cur = best

    # The source and its friends are never suggested.
    blocked = set(graph[source])
    blocked.add(source)
    counts = {}
    for f in graph[source]:
        for other in graph[f]:
            if other not in blocked:
                shared = counts.get(other, 0) + 1
                counts[other] = shared
    ranked = sorted(counts, key=lambda user: (-counts[user], user))
    return [path, [distance], ranked]
