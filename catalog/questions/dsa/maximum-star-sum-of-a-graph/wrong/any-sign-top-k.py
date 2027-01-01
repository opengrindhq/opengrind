def max_star_sum(vals, edges, k):
    n = len(vals)
    around = [[] for _ in range(n)]
    for a, b in edges:
        around[a].append(vals[b])
        around[b].append(vals[a])
    best = None
    for c in range(n):
        taken = sorted(around[c], reverse=True)[:k]
        total = vals[c] + sum(taken)
        if best is None or total > best:
            best = total
    return best
