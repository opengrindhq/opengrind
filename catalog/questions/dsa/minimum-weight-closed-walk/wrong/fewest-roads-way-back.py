import collections


def min_closed_walk(n: int, roads: list[list[int]]) -> int:
    # Wrong on purpose: the way back is the one with the fewest roads, found by breadth-first search, not the cheapest.
    adj = [[] for _ in range(n)]
    for i, (x, y, w) in enumerate(roads):
        adj[x].append((y, w, i))
        adj[y].append((x, w, i))
    best = -1
    for skip, (u, v, w) in enumerate(roads):
        seen = [False] * n
        cost = [0] * n
        seen[u] = True
        queue = collections.deque([u])
        while queue:
            x = queue.popleft()
            for y, c, i in adj[x]:
                if i == skip or seen[y]:
                    continue
                seen[y] = True
                cost[y] = cost[x] + c
                queue.append(y)
        if seen[v]:
            total = w + cost[v]
            if best == -1 or total < best:
                best = total
    return best
