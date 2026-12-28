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
        # Sends go out at multiples of patience[i], strictly before the first reply lands.
        resends = (round_trip - 1) // patience[i]
        last_send = resends * patience[i]
        done = last_send + round_trip
        idle = max(idle, done + 1)
    return idle
