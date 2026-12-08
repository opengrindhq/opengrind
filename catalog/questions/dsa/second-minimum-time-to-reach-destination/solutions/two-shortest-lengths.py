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
    # The lights depend only on how many roads have been crossed, so simulate that many departures.
    t = 0
    for _ in range(second[n]):
        if (t // change) % 2 == 1:
            t = (t // change + 1) * change
        t += time
    return t
