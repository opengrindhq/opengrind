def best_spread(n, edges, price):
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    best = 0
    for root in range(n):
        sums = []
        stack = [(root, -1, price[root])]
        while stack:
            u, parent, total = stack.pop()
            sums.append(total)
            for v in adj[u]:
                if v != parent:
                    stack.append((v, u, total + price[v]))
        best = max(best, max(sums) - min(sums))
    return best
