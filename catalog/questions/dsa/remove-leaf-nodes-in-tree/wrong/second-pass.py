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
    gone = {u for u in range(n) if not children[u]}
    again = {u for u in range(n) if u not in gone and all(c in gone for c in children[u])}
    if 0 in gone or 0 in again:
        return []
    levels = []
    level = [0]
    while level:
        levels.append([value[u] for u in level])
        level = [c for u in level for c in children[u] if c not in gone and c not in again]
    return levels
