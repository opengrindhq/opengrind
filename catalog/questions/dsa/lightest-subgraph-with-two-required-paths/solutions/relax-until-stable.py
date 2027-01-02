def minimum_weight(n: int, edges: list[list[int]], src1: int, src2: int, dest: int) -> int:
    INF = float("inf")

    def settle(start, backwards):
        dist = [INF] * n
        dist[start] = 0
        changed = True
        while changed:
            changed = False
            for a, b, w in edges:
                u, v = (b, a) if backwards else (a, b)
                if dist[u] + w < dist[v]:
                    dist[v] = dist[u] + w
                    changed = True
        return dist

    from_src1 = settle(src1, False)
    from_src2 = settle(src2, False)
    to_dest = settle(dest, True)
    best = INF
    for v in range(n):
        total = from_src1[v] + from_src2[v] + to_dest[v]
        best = min(best, total)
    return -1 if best >= INF else best
