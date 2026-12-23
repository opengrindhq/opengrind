def network_delay_time(times: list[list[int]], n: int, k: int) -> int:
    INF = float("inf")
    best = [INF] * (n + 1)
    best[k] = 0
    # Some fastest route has at most n - 1 links, so n - 1 passes over every link are enough.
    for passes in range(1, n):
        changed = False
        for u, v, w in times:
            arrival = best[u] + w
            if arrival < best[v]:
                best[v] = arrival
                changed = True
        if not changed:
            break
    worst = max(best[1:])
    return -1 if worst == INF else worst
