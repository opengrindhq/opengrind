def greatest_distance(n: int, made: list[list[int]]) -> int:
    # The greatest distance between two users, looking only at the users each start reached.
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
        longest = max(longest, far)
    return longest


def earliest_time(n: int, edges: list[list[int]], k: int) -> int:
    # Wrong on purpose: a pair with no path at all is never counted as too far apart.
    made = []
    for edge in sorted(edges):
        made.append(edge)
        if greatest_distance(n, made) <= k:
            return edge[0]
    return -1
