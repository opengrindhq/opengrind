def earliest_arrival(n: int, edges: list[list[int]], periods: list[int], src: int, des: int) -> int:
    inf = 1 << 62
    dist = [inf] * n
    dist[src] = 0
    changed = True
    while changed:
        changed = False
        for u, v, w in edges:
            for a, b in ((u, v), (v, u)):
                if dist[a] == inf:
                    continue
                p = periods[a]
                leave = -(-dist[a] // p) * p
                if leave + w < dist[b]:
                    dist[b] = leave + w
                    changed = True
    return dist[des] if dist[des] < inf else -1
