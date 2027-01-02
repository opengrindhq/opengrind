def earliest_arrival(n: int, channels: list[list[int]], source: int, dest: int) -> int:
    # Wrong on purpose: goes over the channels once, so the order they are listed in decides the answer.
    inf = float("inf")
    arrive = [inf] * n
    arrive[source] = 0
    for a, b, t in channels:
        for u, v in ((a, b), (b, a)):
            if arrive[u] == inf:
                continue
            when = max(arrive[u], t)
            if when < arrive[v]:
                arrive[v] = when
    return arrive[dest] if arrive[dest] < inf else -1
