def greatest_distance(n: int, made: list[list[int]], k: int) -> int:
    # The greatest distance between two users, or n if someone can't be reached.
    # Stops at the first distance over k.
    adj = [[] for _ in range(n)]
    for _, a, b in made:
        adj[a].append(b)
        adj[b].append(a)
    longest = 0
    for s in range(n):
        dist = [-1] * n
        dist[s] = 0
        ring = {s}
        far = 0
        while ring := {v for u in ring for v in adj[u] if dist[v] < 0}:
            far += 1
            for v in ring:
                dist[v] = far
        missing = dist.count(-1)
        if missing > 0:
            return n
        if far > k:
            return far
        longest = max(longest, far)
    return longest


def earliest_time(n: int, edges: list[list[int]], k: int) -> int:
    edges = sorted(edges)
    made = edges
    longest = greatest_distance(n, made, k)
    if longest > k:
        return -1
    lo, hi = 0, len(edges) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        made = edges[:mid + 1]
        longest = greatest_distance(n, made, k)
        if longest <= k:
            hi = mid
        else:
            lo = mid + 1
    return edges[lo][0]
