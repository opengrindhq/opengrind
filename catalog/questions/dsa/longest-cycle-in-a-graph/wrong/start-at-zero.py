def longest_cycle(edges: list[int]) -> int:
    # Wrong on purpose: walks only from node 0, so a cycle the walk never reaches is missed.
    step_of: dict[int, int] = {}
    node, step = 0, 0
    while node != -1 and node not in step_of:
        step_of[node] = step
        step += 1
        node = edges[node]
    if node == -1:
        return -1
    return step - step_of[node]
