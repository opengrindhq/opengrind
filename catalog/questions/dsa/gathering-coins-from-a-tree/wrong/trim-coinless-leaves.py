def collect_the_coins(coins: list[int], edges: list[list[int]]) -> int:
    # Wrong on purpose: trims only the coinless leaves, and forgets that a coin two edges away counts.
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
    leaves = [v for v in range(n) if deg[v] == 1 and coins[v] == 0]
    while leaves:
        v = leaves.pop()
        removed[v] = True
        remaining -= 1
        for u in adj[v]:
            if not removed[u]:
                deg[u] -= 1
                if deg[u] == 1 and coins[u] == 0:
                    leaves.append(u)
    return 2 * max(0, remaining - 1)
