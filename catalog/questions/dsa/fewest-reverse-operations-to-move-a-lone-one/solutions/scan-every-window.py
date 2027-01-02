def min_reverse_operations(n, p, banned, k):
    blocked = set(banned)
    dist = [-1] * n
    dist[p] = 0
    queue = [p]
    for q in queue:
        moves = dist[q] + 1
        # Blocks of k cells that hold q start at every s in this range.
        for s in range(max(0, q - k + 1), min(q, n - k) + 1):
            end = s + k - 1
            t = s + end - q  # where the 1 lands: as far from the block's end as q is from its start
            if t not in blocked and dist[t] == -1:
                dist[t] = moves
                queue.append(t)
    return dist
