def longest_cycle(edges: list[int]) -> int:
    # Wrong on purpose: counts every node the walk passed, including the tail that leads into the loop.
    n = len(edges)
    walk_of = [-1] * n
    best = -1
    for start in range(n):
        if walk_of[start] != -1:
            continue
        node, step = start, 0
        while node != -1 and walk_of[node] == -1:
            walk_of[node] = start
            step += 1
            node = edges[node]
        if node != -1 and walk_of[node] == start:
            best = max(best, step)
    return best
