def collect_coins(coins: list[int], edges: list[list[int]]) -> int:
    # Wrong on purpose: prune coin-free leaves, then double every remaining edge as if the walk had to return.
    n = len(coins)
    if 1 not in coins:
        return 0
    adj = [[] for _ in range(n)]
    deg = [0] * n
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
        deg[u] += 1
        deg[v] += 1
    alive = [True] * n
    stack = [i for i in range(n) if deg[i] <= 1 and coins[i] == 0]
    while stack:
        u = stack.pop()
        alive[u] = False
        for v in adj[u]:
            if alive[v]:
                deg[v] -= 1
                if deg[v] == 1 and coins[v] == 0:
                    stack.append(v)
    return 2 * (sum(alive) - 1)
