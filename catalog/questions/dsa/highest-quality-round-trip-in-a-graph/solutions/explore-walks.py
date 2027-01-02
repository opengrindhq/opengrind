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
        seconds_left = max_time - spent
        for nxt, time in roads[node]:
            if time > seconds_left:
                continue
            gain = values[nxt] if times_on_trip[nxt] == 0 else 0
            times_on_trip[nxt] += 1
            explore(nxt, spent + time, quality + gain)
            times_on_trip[nxt] -= 1

    explore(0, 0, values[0])
    return best
