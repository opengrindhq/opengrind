from collections import deque


def network_becomes_idle(edges: list[list[int]], patience: list[int]) -> int:
    # Wrong on purpose: a resend that lands exactly when the reply arrives is counted too.
    n = len(patience)
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    dist = [-1] * n
    dist[0] = 0
    queue = deque([0])
    while queue:
        u = queue.popleft()
        for v in adj[u]:
            if dist[v] < 0:
                dist[v] = dist[u] + 1
                queue.append(v)
    idle = 0
    for i in range(1, n):
        round_trip = 2 * dist[i]
        last_send = round_trip // patience[i] * patience[i]
        idle = max(idle, last_send + round_trip + 1)
    return idle
