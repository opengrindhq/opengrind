def minimum_vertex_cover(n: int, edges: list[list[int]]) -> int:
    adj = [0] * n
    for a, b in edges:
        adj[a - 1] |= 1 << (b - 1)
        adj[b - 1] |= 1 << (a - 1)

    def solve(mask: int) -> int:
        best_v, best_d = -1, 0
        for v in range(n):
            if not (mask >> v) & 1:
                continue
            nb = adj[v] & mask
            d = nb.bit_count()
            if d == 1:
                # A node with one edge left: its neighbour is always in some smallest cover.
                return 1 + solve(mask & ~nb)
            if d > best_d:
                best_d, best_v = d, v
        if best_d == 0:
            return 0
        nb = adj[best_v] & mask
        take_v = 1 + solve(mask & ~(1 << best_v))
        take_n = nb.bit_count() + solve(mask & ~nb & ~(1 << best_v))
        return min(take_v, take_n)

    return solve((1 << n) - 1)
