def max_star_sum(vals, edges, k):
    n = len(vals)
    around = [[] for _ in range(n)]
    for a, b in edges:
        around[a].append(vals[b])
        around[b].append(vals[a])
    best = None
    for c in range(n):
        taken = [v for v in around[c] if v > 0][:k]
        total = vals[c] + sum(taken)
        if best is None or total > best:
            best = total
    return best
