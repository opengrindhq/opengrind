def collect_coins(coins: list[int], edges: list[list[int]]) -> int:
    n = len(coins)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    best = 2 * n
    for start in range(n):
        dist = [0] * n
        parent = [-1] * n
        order = [start]
        last = start
        for node in order:
            if coins[node]:
                last = node  # nearest nodes come first, so this ends on a farthest coin
            for near in adj[node]:
                if near != parent[node]:
                    parent[near], dist[near] = node, dist[node] + 1
                    order.append(near)
        # An edge is needed when a coin lies past it, seen from start.
        has_coin = coins[:]
        needed = 0
        for node in order[:0:-1]:  # farthest first, without the start
            if has_coin[node]:
                needed += 1
                has_coin[parent[node]] = 1
        once = dist[last]
        moves = 2 * needed - once
        best = min(best, moves)
    return best
