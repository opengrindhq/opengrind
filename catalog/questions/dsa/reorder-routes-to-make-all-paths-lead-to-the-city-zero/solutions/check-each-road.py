def min_reorder(n: int, connections: list[list[int]]) -> int:
    adjacent = [[] for _ in range(n)]
    for index, (a, b) in enumerate(connections):
        adjacent[a].append((b, index))
        adjacent[b].append((a, index))
    changes = 0
    for index, (a, b) in enumerate(connections):
        # Cut this road, then see whether city 0 can still reach the road's start city.
        reached = [False] * n
        reached[0] = True
        stack = [0]
        while stack:
            city = stack.pop()
            for nxt, road in adjacent[city]:
                if road != index and not reached[nxt]:
                    reached[nxt] = True
                    stack.append(nxt)
        if reached[a]:
            changes += 1
    return changes
