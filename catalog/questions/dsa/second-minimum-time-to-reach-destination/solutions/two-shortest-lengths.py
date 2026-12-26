from collections import deque


def second_minimum(n: int, edges: list[list[int]], time: int, change: int) -> int:
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    # Fewest roads to each intersection, and the next larger road count that also reaches it.
    first = [-1] * (n + 1)
    second = [-1] * (n + 1)
    first[1] = 0
    queue = deque([(1, 0)])
    while queue:
        u, d = queue.popleft()
        for v in adj[u]:
            nd = d + 1
            if first[v] == -1:
                first[v] = nd
                queue.append((v, nd))
            elif second[v] == -1 and nd > first[v]:
                second[v] = nd
                queue.append((v, nd))
    # The lights depend only on how many roads have been crossed, so walk that many roads.
    t = 0
    for road in range(1, second[n] + 1):
        phase = t // change
        leave = t if phase % 2 == 0 else (phase + 1) * change  # an odd phase is red: wait for green
        t = leave + time
    return t
