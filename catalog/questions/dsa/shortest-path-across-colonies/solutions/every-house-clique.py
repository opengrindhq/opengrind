from collections import deque


def shortest_path(colonies: int, houses: int, paths: list[list[int]], source_colony: int, source_house: int, target_colony: int, target_house: int) -> int:
    total = colonies * houses
    adj = [[] for _ in range(total)]
    for fc, fh, tc, th in paths:
        adj[fc * houses + fh].append(tc * houses + th)
    for c in range(colonies):
        for h in range(houses):
            v = c * houses + h
            for other in range(c * houses, (c + 1) * houses):
                if other != v:
                    adj[v].append(other)
            if h == houses - 1 and c + 1 < colonies:
                adj[v].append(v + 1)
            if h == 0 and c > 0:
                adj[v].append(v - 1)
    start = source_colony * houses + source_house
    goal = target_colony * houses + target_house
    dist = [-1] * total
    dist[start] = 0
    queue = deque([start])
    while queue:
        v = queue.popleft()
        if v == goal:
            return dist[v]
        for u in adj[v]:
            if dist[u] == -1:
                dist[u] = dist[v] + 1
                queue.append(u)
    return -1
