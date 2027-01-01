def max_star_sum(vals, edges, k):
    n = len(vals)
    around = [[] for _ in range(n)]  # the values of each node's neighbours
    for a, b in edges:
        around[a].append(vals[b])
        around[b].append(vals[a])
    best = None
    for c in range(n):
        # Every star at c: the neighbours it takes and its sum. The first takes none.
        stars = [([], vals[c])]
        for v in around[c]:
            stars += [(taken + [v], total + v) for taken, total in stars if len(taken) < k]
        top = max(range(len(stars)), key=lambda i: stars[i][1])
        taken, total = stars[top]
        if best is None or total > best:
            best = total
    return best
