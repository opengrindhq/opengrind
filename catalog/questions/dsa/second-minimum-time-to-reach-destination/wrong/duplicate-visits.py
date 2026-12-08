from collections import deque


def second_minimum(n: int, edges: list[list[int]], time: int, change: int) -> int:
    # Wrong on purpose: the second visit to an intersection is kept even when it has the same road count as the first.
    adj = [[] for _ in range(n + 1)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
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
            elif second[v] == -1:
                second[v] = nd
                queue.append((v, nd))
    t = 0
    for _ in range(second[n]):
        if (t // change) % 2 == 1:
            t = (t // change + 1) * change
        t += time
    return t
