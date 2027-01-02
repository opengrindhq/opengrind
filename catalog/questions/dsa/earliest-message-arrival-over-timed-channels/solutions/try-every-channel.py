def earliest_arrival(n: int, channels: list[list[int]], source: int, dest: int) -> int:
    inf = float("inf")
    arrive = [inf] * n
    arrive[source] = 0
    changed = True
    while changed:
        changed = False
        for a, b, t in channels:
            for u, v in ((a, b), (b, a)):  # a channel works both ways
                if arrive[u] == inf:
                    continue
                when = max(arrive[u], t)  # wait if the channel isn't open yet
                if when < arrive[v]:
                    arrive[v] = when
                    changed = True
    return arrive[dest] if arrive[dest] < inf else -1
