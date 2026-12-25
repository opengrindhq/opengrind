def longest_cycle(edges: list[int]) -> int:
    n = len(edges)
    best = -1
    for start in range(n):
        step_of: dict[int, int] = {}  # the step at which this walk reached each node
        node, step = start, 0
        while node != -1 and node not in step_of:
            step_of[node] = step
            step += 1
            node = edges[node]
        if node != -1:
            first = step_of[node]  # when this walk first reached the node
            loop = step - first
            best = max(best, loop)
    return best
