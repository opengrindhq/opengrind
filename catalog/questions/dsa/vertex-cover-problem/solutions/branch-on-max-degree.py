def minimum_vertex_cover(n: int, edges: list[list[int]]) -> int:
    adj = [0] * (n + 1)  # bit u of adj[v] is 1 when an edge joins u and v
    for a, b in edges:
        adj[a] |= 1 << b
        adj[b] |= 1 << a

    # The fewest nodes that cover every edge with both ends in mask.
    def solve(mask: int) -> int:
        left = [v for v in range(1, n + 1) if mask >> v & 1]
        busiest, most = 0, 0
        for v in left:
            ends = adj[v] & mask
            count = ends.bit_count()
            if count == 1:
                # A node with one edge left: its neighbour is always in some smallest cover.
                take = [u for u in left if ends >> u & 1]
                return len(take) + solve(mask & ~ends)
            if count > most:
                busiest, most = v, count
        if most == 0:
            return 0
        rest = mask & ~(1 << busiest)
        take = [busiest]
        if_in = len(take) + solve(rest)
        ends = adj[busiest] & mask
        take = [u for u in left if ends >> u & 1]
        if_out = len(take) + solve(rest & ~ends)
        fewest = min(if_in, if_out)
        return fewest

    return solve((1 << (n + 1)) - 2)
