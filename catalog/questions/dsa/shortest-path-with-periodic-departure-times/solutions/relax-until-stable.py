def earliest_arrival(n: int, edges: list[list[int]], periods: list[int], src: int, des: int) -> int:
    inf = float("inf")
    best = [inf] * n
    best[src] = 0
    changed = True
    while changed:
        changed = False
        for u, v, w in edges:
            for a, b in ((u, v), (v, u)):
                if best[a] == inf:
                    continue
                p = periods[a]
                leave = -(-best[a] // p) * p
                arrive = leave + w
                if arrive < best[b]:
                    best[b] = arrive
                    changed = True
    return best[des] if best[des] < inf else -1
