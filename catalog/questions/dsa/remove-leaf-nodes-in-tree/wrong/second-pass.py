def remove_leaves(tree: list[int]) -> list[list[int]]:
    # Wrong on purpose: a second pass also drops a parent that lost all its children in the first pass.
    value = [tree[0]]
    children = [[]]
    pos = 1
    u = 0
    while u < len(value):
        count = tree[pos]
        pos += 1
        for _ in range(count):
            value.append(tree[pos])
            pos += 1
            children.append([])
            children[u].append(len(value) - 1)
        u += 1
    n = len(value)
    once = [len(children[u]) > 0 for u in range(n)]
    twice = [once[u] and any(once[c] for c in children[u]) for u in range(n)]
    if not twice[0]:
        return []
    levels = []
    level = [0]
    while level:
        levels.append([value[u] for u in level])
        level = [c for u in level for c in children[u] if twice[c]]
    return levels
