from collections import deque


def maximum_invitations(favorite):
    n = len(favorite)
    indeg = [0] * n
    for f in favorite:
        indeg[f] += 1

    # depth[v] is the longest line of fans that feeds into v, not counting v itself.
    depth = [0] * n
    queue = deque(i for i in range(n) if indeg[i] == 0)
    while queue:
        u = queue.popleft()
        v = favorite[u]
        depth[v] = max(depth[v], depth[u] + 1)
        indeg[v] -= 1
        if indeg[v] == 0:
            queue.append(v)

    # Whatever still has a fan pointing at it is on a ring.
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
            pair_total += 2 + depth[a] + depth[b]
        else:
            best_ring = max(best_ring, len(ring))
    return max(best_ring, pair_total)
