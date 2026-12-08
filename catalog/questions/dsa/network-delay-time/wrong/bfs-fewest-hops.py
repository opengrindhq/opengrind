from collections import deque


def network_delay_time(times: list[list[int]], n: int, k: int) -> int:
    # Wrong on purpose: a breadth-first search finds the fewest links, not the least time.
    adj = [[] for _ in range(n + 1)]
    for u, v, w in times:
        adj[u].append((v, w))
    arrive = {k: 0}
    queue = deque([k])
    while queue:
        u = queue.popleft()
        for v, w in adj[u]:
            if v not in arrive:
                arrive[v] = arrive[u] + w
                queue.append(v)
    if len(arrive) < n:
        return -1
    return max(arrive.values())
