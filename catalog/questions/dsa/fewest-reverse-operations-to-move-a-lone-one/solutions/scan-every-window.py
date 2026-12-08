def min_reverse_operations(n, p, banned, k):
    blocked = set(banned)
    dist = [-1] * n
    dist[p] = 0
    queue = [p]
    for q in queue:
        # Blocks of k cells that hold q start at every s in this range.
        for s in range(max(0, q - k + 1), min(q, n - k) + 1):
            t = 2 * s + k - 1 - q  # where the 1 lands after reversing this block
            if t not in blocked and dist[t] == -1:
                dist[t] = dist[q] + 1
                queue.append(t)
    return dist
