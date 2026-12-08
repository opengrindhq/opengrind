def best_round_trip(values: list[int], edges: list[list[int]], max_time: int) -> int:
    n = len(values)
    roads = [[] for _ in range(n)]
    for u, v, time in edges:
        roads[u].append((v, time))
        roads[v].append((u, time))
    # How many times each node is on the current trip. A node's value counts only while this is above zero.
    times_on_trip = [0] * n
    times_on_trip[0] = 1
    best = values[0]

    def explore(node: int, spent: int, quality: int) -> None:
        nonlocal best
        if node == 0:
            best = max(best, quality)
        for nxt, time in roads[node]:
            if spent + time > max_time:
                continue
            first_visit = times_on_trip[nxt] == 0
            times_on_trip[nxt] += 1
            explore(nxt, spent + time, quality + (values[nxt] if first_visit else 0))
            times_on_trip[nxt] -= 1

    explore(0, 0, values[0])
    return best
