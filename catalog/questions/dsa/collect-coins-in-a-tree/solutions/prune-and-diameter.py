def collect_coins(coins: list[int], edges: list[list[int]]) -> int:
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
    # What is left is the smallest subtree that holds every coin.
    def farthest(src):
        dist = {src: 0}
        order = [src]
        for x in order:
            for y in adj[x]:
                if alive[y] and y not in dist:
                    dist[y] = dist[x] + 1
                    order.append(y)
        return order[-1], dist[order[-1]]
    start = alive.index(True)
    a, _ = farthest(start)
    _, diameter = farthest(a)
    return 2 * (sum(alive) - 1) - diameter
