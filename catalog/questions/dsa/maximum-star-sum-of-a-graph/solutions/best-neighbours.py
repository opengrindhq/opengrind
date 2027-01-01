def max_star_sum(vals, edges, k):
    n = len(vals)
    around = [[] for _ in range(n)]  # the values of each node's neighbours
    for a, b in edges:
        around[a].append(vals[b])
        around[b].append(vals[a])
    best = None
    for c in range(n):
        # Only positive neighbours can raise the sum, and a star takes the largest of them.
        positive = sorted((v for v in around[c] if v > 0), reverse=True)
        taken = positive[:k]
        total = vals[c] + sum(taken)
        if best is None or total > best:
            best = total
    return best
