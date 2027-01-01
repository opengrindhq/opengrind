def collect_the_coins(coins: list[int], edges: list[list[int]]) -> int:
    n = len(coins)
    adj: list[list[int]] = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    best = 2 * (n - 1)
    for start in range(n):
        # List each vertex with its parent, outward from start, so a vertex comes after its parent.
        order = [(start, -1)]
        for v, parent in order:
            order.extend([(u, v) for u in adj[v] if u != parent])
        # below[v]: edges from v out to the farthest coin past it, or a negative number when there is none.
        below = [0 if c == 1 else -n for c in coins]
        for v, parent in reversed(order[1:]):
            below[parent] = max(below[parent], below[v] + 1)
        # When that coin is two or more edges past v, it can't be collected from v's parent: step onto v.
        walked = [v for v, parent in order[1:] if below[v] >= 2]
        moves = 2 * len(walked)
        best = min(best, moves)
    return best
