from collections import deque


def second_minimum(n: int, edges: list[list[int]], time: int, change: int) -> int:
    # Wrong on purpose: assumes the second time is the fastest route plus one back-and-forth trip.
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    dist = [-1] * (n + 1)
    dist[1] = 0
    queue = deque([1])
    while queue:
        u = queue.popleft()
        for v in adj[u]:
            if dist[v] == -1:
                dist[v] = dist[u] + 1
                queue.append(v)
    t = 0
    for _ in range(dist[n] + 2):
        if (t // change) % 2 == 1:
            t = (t // change + 1) * change
        t += time
    return t
