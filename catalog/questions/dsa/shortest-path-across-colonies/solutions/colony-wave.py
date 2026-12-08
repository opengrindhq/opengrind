from collections import deque


def shortest_path(colonies: int, houses: int, paths: list[list[int]], source_colony: int, source_house: int, target_colony: int, target_house: int) -> int:
    total = colonies * houses
    adj = [[] for _ in range(total)]
    for fc, fh, tc, th in paths:
        adj[fc * houses + fh].append(tc * houses + th)
    start = source_colony * houses + source_house
    goal = target_colony * houses + target_house
    dist = [-1] * total
    dist[start] = 0
    opened = [False] * colonies
    queue = deque([start])
    while queue:
        v = queue.popleft()
        if v == goal:
            return dist[v]
        d = dist[v]
        c, h = divmod(v, houses)
        nxt = list(adj[v])
        if h == houses - 1 and c + 1 < colonies:
            nxt.append(v + 1)
        if h == 0 and c > 0:
            nxt.append(v - 1)
        if not opened[c]:
            # Every house of this colony is one second away from this one.
            opened[c] = True
            nxt.extend(range(c * houses, (c + 1) * houses))
        for u in nxt:
            if dist[u] == -1:
                dist[u] = d + 1
                queue.append(u)
    return -1
