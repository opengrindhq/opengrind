def minimum_fuel_cost(roads: list[list[int]], seats: int) -> int:
    n = len(roads) + 1
    adj = [[] for _ in range(n)]
    for a, b in roads:
        adj[a].append(b)
        adj[b].append(a)
    # Breadth-first order from the capital: every city comes after its parent.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    i = 0
    while i < len(order):
        v = order[i]
        i += 1
        for w in adj[v]:
            if not seen[w]:
                seen[w] = True
                parent[w] = v
                order.append(w)
    below = [1] * n
    fuel = 0
    # Children are handled before their parents, so each count is complete when it is used.
    for v in reversed(order[1:]):
        people = below[v]
        cars = (people + seats - 1) // seats  # rounded up: a car with a free seat still drives
        fuel += cars
        p = parent[v]
        below[p] += people
    return fuel
