def collect_the_coins(coins: list[int], edges: list[list[int]]) -> int:
    n = len(coins)
    if sum(coins) == 0:
        return 0
    adj: list[list[int]] = [[] for _ in range(n)]
    deg = [0] * n
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
        deg[a] += 1
        deg[b] += 1
    removed = [False] * n
    remaining = n
    # Strip leaves that hold no coin, again and again, until every leaf holds one.
    leaves = [v for v in range(n) if deg[v] == 1 and coins[v] == 0]
    waiting = len(leaves)
    while waiting > 0:
        v = leaves.pop()
        removed[v] = True
        remaining -= 1
        for u in adj[v]:
            if not removed[u]:
                deg[u] -= 1
                if deg[u] == 1 and coins[u] == 0:
                    leaves.append(u)
        waiting = len(leaves)
    # Two more layers of leaves can go: their coins are collected from reach = 1, then 2 edges away.
    layer = [v for v in range(n) if not removed[v] and deg[v] <= 1]
    for reach in (1, 2):
        nxt: list[int] = []
        for v in layer:
            removed[v] = True
            remaining -= 1
            for u in adj[v]:
                if not removed[u]:
                    deg[u] -= 1
                    if deg[u] == 1:
                        nxt.append(u)
        layer = nxt
    edges_left = max(0, remaining - 1)
    return 2 * edges_left
