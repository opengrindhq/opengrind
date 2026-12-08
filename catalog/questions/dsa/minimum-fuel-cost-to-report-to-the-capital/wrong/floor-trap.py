def minimum_fuel_cost(roads: list[list[int]], seats: int) -> int:
    # Wrong on purpose: the cars for each road are rounded down instead of up.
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
        fuel += below[v] // seats
        below[parent[v]] += below[v]
    return fuel
