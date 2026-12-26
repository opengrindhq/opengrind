from collections import deque


def min_score(n, roads):
    adjacent = [[] for _ in range(n + 1)]
    for a, b, length in roads:
        adjacent[a].append((b, length))
        adjacent[b].append((a, length))

    seen = [False] * (n + 1)
    seen[1] = True
    pending = deque([1])
    shortest = 10 ** 9
    while pending:
        city = pending.popleft()
        for other, length in adjacent[city]:
            # A route may reuse roads, so every road the walk touches counts.
            shortest = min(shortest, length)
            if not seen[other]:
                seen[other] = True
                pending.append(other)
    return shortest
