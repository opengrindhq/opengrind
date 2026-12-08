def min_reverse_operations(n, p, banned, k):
    # Wrong on purpose: a block is skipped when any of its cells is banned, not only the cell the 1 lands on.
    blocked = set(banned)
    dist = [-1] * n
    dist[p] = 0
    queue = [p]
    for q in queue:
        for s in range(max(0, q - k + 1), min(q, n - k) + 1):
            if any(c in blocked for c in range(s, s + k)):
                continue
            t = 2 * s + k - 1 - q
            if dist[t] == -1:
                dist[t] = dist[q] + 1
                queue.append(t)
    return dist
