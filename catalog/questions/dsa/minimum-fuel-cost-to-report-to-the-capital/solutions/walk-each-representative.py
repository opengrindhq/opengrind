def minimum_fuel_cost(roads: list[list[int]], seats: int) -> int:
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
    # Each representative walks up to the capital, adding one to the count of every road on the way.
    carried = [0] * n
    for city in range(1, n):
        v = city
        while v != 0:
            carried[v] += 1
            v = parent[v]
    fuel = 0
    # Road v joins city v to its parent.
    for v in range(1, n):
        people = carried[v]
        cars = (people + seats - 1) // seats  # rounded up: a car with a free seat still drives
        fuel += cars
    return fuel
