def greatest_distance(n: int, made: list[list[int]]) -> int:
    # The greatest distance between two users, or n if someone can't be reached.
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
        longest = max(longest, far)
    return longest


def earliest_time(n: int, edges: list[list[int]], k: int) -> int:
    # Wrong on purpose: stops once everyone can reach everyone, however long the way is.
    made = []
    for edge in sorted(edges):
        made.append(edge)
        if greatest_distance(n, made) < n:
            return edge[0]
    return -1
