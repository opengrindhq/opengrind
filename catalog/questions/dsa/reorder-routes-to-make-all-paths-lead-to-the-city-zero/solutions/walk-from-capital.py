from collections import deque


def min_reorder(n: int, connections: list[list[int]]) -> int:
    # Each road is usable both ways. Walking a road in its own direction, away from city 0, costs one reversal.
    neighbours = [[] for _ in range(n)]
    for a, b in connections:
        neighbours[a].append((b, 1))
        neighbours[b].append((a, 0))
    seen = [False] * n
    seen[0] = True
    pending = deque([0])
    changes = 0
    while pending:
        city = pending.popleft()
        for nxt, cost in neighbours[city]:
            if not seen[nxt]:
                seen[nxt] = True
                changes += cost
                pending.append(nxt)
    return changes
