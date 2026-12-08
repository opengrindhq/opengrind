def leaves_same_level(values: list[int]) -> bool:
    # Wrong on purpose: compares only the first and the last leaf found walking left first.
    n = len(values)
    reals = [j for j in range(n) if values[j] != -1]
    slot = {e: k for k, e in enumerate(reals)}

    def kids(e):
        a, b = 2 * slot[e] + 1, 2 * slot[e] + 2
        return [x for x in (a, b) if x < n and values[x] != -1]

    leaf_depths = []
    stack = [(0, 0)]
    while stack:
        e, d = stack.pop()
        children = kids(e)
        if not children:
            leaf_depths.append(d)
        for c in reversed(children):
            stack.append((c, d + 1))
    return leaf_depths[0] == leaf_depths[-1]
