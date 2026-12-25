def longest_cycle(edges: list[int]) -> int:
    n = len(edges)
    walk_of = [-1] * n   # the walk that first reached each node
    step_of = [0] * n    # the step at which that walk reached it
    best = -1
    for start in range(n):
        if walk_of[start] != -1:
            continue
        node, step = start, 0
        while node != -1 and walk_of[node] == -1:
            walk_of[node] = start
            step_of[node] = step
            step += 1
            node = edges[node]
        # Reaching a node this same walk already passed through closes a loop.
        if node != -1 and walk_of[node] == start:
            first = step_of[node]  # when this walk first reached the node
            loop = step - first
            best = max(best, loop)
    return best
