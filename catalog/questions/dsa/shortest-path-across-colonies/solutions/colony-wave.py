from collections import deque


def shortest_path(colonies: int, houses: int, paths: list[list[int]], source_colony: int, source_house: int, target_colony: int, target_house: int) -> int:
    total = colonies * houses
    adj = [[] for _ in range(total)]
    for fc, fh, tc, th in paths:
        adj[fc * houses + fh].append(tc * houses + th)
    start = source_colony * houses + source_house
    goal = target_colony * houses + target_house
    dist = [-1] * total  # fewest seconds to each house; -1 means no time yet
    dist[start] = 0
    opened = [False] * colonies
    queue = deque([start])
    while queue:
        v = queue.popleft()
        c, h = divmod(v, houses)
        d = dist[v]
        moves = []  # the houses to try from here
        if v == goal:
            return d
        moves.extend(adj[v])
        if h == houses - 1 and c + 1 < colonies:
            moves.append(v + 1)
        if h == 0 and c > 0:
            moves.append(v - 1)
        if not opened[c]:
            # The first house taken here gives the whole colony its time, once.
            opened[c] = True
            moves.extend(range(c * houses, (c + 1) * houses))
        after = d + 1
        for u in moves:
            if dist[u] == -1:
                dist[u] = after
                queue.append(u)
    return -1
