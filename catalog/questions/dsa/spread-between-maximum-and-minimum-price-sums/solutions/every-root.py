def best_spread(n, edges, price):
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    best = 0
    for root in range(n):
        # sums[u]: the price sum of the path from this root to u.
        sums = [0] * n
        stack = [(root, -1, price[root])]
        while stack:
            u, parent, total = stack.pop()
            sums[u] = total
            for v in adj[u]:
                if v != parent:
                    stack.append((v, u, total + price[v]))
        largest = max(sums)
        smallest = min(sums)
        spread = largest - smallest
        best = max(best, spread)
    return best
