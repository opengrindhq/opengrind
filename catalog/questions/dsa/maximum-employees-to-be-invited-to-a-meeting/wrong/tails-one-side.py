from collections import deque


def maximum_invitations(favorite):
    # Wrong on purpose: for each pair, only the longer line of fans behind it is counted.
    n = len(favorite)
    indeg = [0] * n
    for f in favorite:
        indeg[f] += 1
    depth = [0] * n
    queue = deque(i for i in range(n) if indeg[i] == 0)
    while queue:
        u = queue.popleft()
        v = favorite[u]
        depth[v] = max(depth[v], depth[u] + 1)
        indeg[v] -= 1
        if indeg[v] == 0:
            queue.append(v)
    visited = [False] * n
    best_ring = 0
    pair_total = 0
    for i in range(n):
        if indeg[i] == 0 or visited[i]:
            continue
        ring = []
        j = i
        while not visited[j]:
            visited[j] = True
            ring.append(j)
            j = favorite[j]
        if len(ring) == 2:
            a, b = ring
            pair_total += 2 + max(depth[a], depth[b])
        else:
            best_ring = max(best_ring, len(ring))
    return max(best_ring, pair_total)
