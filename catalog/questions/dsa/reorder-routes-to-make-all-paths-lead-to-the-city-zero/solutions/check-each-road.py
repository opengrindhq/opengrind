def min_reorder(n: int, connections: list[list[int]]) -> int:
    adjacent = [[] for _ in range(n)]
    for index, (a, b) in enumerate(connections):
        adjacent[a].append((b, index))
        adjacent[b].append((a, index))
    changes = 0
    for index, (a, b) in enumerate(connections):
        # Cut this road, then see whether city 0 is still joined to the road's start city.
        reached = {0}
        stack = [0]
        while stack:
            city = stack.pop()
            for nxt, road in adjacent[city]:
                if road != index and nxt not in reached:
                    reached.add(nxt)
                    stack.append(nxt)
        if a in reached:
            changes += 1
    return changes
