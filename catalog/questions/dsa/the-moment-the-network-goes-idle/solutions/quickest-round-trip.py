from collections import deque


def network_becomes_idle(edges: list[list[int]], patience: list[int]) -> int:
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
        # The last resend is the latest multiple of patience[i] that is still before the reply lands.
        last_send = (round_trip - 1) // patience[i] * patience[i]
        idle = max(idle, last_send + round_trip + 1)
    return idle
