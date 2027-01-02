def best_round_trip(values: list[int], edges: list[list[int]], max_time: int) -> int:
    n = len(values)
    roads = [[] for _ in range(n)]
    for u, v, time in edges:
        roads[u].append((v, time))
        roads[v].append((u, time))
    best = 0
    # Every trip found so far, written out node by node, with its seconds. Longer trips join the end as we read.
    trips = [([0], 0)]
    for trip, spent in trips:
        node = trip[-1]
        quality = 0
        if node == 0:
            nodes = set(trip)
            for visited in nodes:
                quality += values[visited]
            best = max(best, quality)
        for nxt, time in roads[node]:
            if spent + time <= max_time:
                trips.append((trip + [nxt], spent + time))
    return best
