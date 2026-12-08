def best_round_trip(values: list[int], edges: list[list[int]], max_time: int) -> int:
    # Wrong on purpose: adds a node's value on every arrival, so a node passed twice counts twice.
    n = len(values)
    roads = [[] for _ in range(n)]
    for u, v, time in edges:
        roads[u].append((v, time))
        roads[v].append((u, time))
    best = values[0]

    def explore(node: int, spent: int, total: int) -> None:
        nonlocal best
        if node == 0:
            best = max(best, total)
        for nxt, time in roads[node]:
            if spent + time <= max_time:
                explore(nxt, spent + time, total + values[nxt])

    explore(0, 0, values[0])
    return best
