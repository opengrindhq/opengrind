def minimum_fuel_cost(roads: list[list[int]], seats: int) -> int:
    # Wrong on purpose: every representative is counted as needing a car of their own on each road.
    n = len(roads) + 1
    adj = [[] for _ in range(n)]
    for a, b in roads:
        adj[a].append(b)
        adj[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    queue = [0]
    for v in queue:
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                queue.append(w)
    below = [1] * n
    fuel = 0
    for v in reversed(queue[1:]):
        fuel += below[v]
        below[parent[v]] += below[v]
    return fuel
