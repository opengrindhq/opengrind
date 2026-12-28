from collections import deque


def shortest_path(colonies: int, houses: int, paths: list[list[int]], source_colony: int, source_house: int, target_colony: int, target_house: int) -> int:
    total = colonies * houses
    adj = [[] for _ in range(total)]
    for fc, fh, tc, th in paths:
        adj[fc * houses + fh].append(tc * houses + th)
    for colony in range(colonies):
        first = colony * houses
        last = first + houses - 1
        for v in range(first, last + 1):
            adj[v] += [u for u in range(first, last + 1) if u != v]
        if colony + 1 < colonies:
            adj[last].append(last + 1)
            adj[last + 1].append(last)
    start = source_colony * houses + source_house
    goal = target_colony * houses + target_house
    dist = [-1] * total  # fewest seconds to each house; -1 means no time yet
    dist[start] = 0
    queue = deque([start])
    while queue:
        v = queue.popleft()
        c, h = divmod(v, houses)
        d = dist[v]
        moves = adj[v]
        if v == goal:
            return d
        after = d + 1
        for u in moves:
            if dist[u] == -1:
                dist[u] = after
                queue.append(u)
    return -1
