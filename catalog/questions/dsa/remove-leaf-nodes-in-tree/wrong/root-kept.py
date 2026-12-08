def remove_leaves(tree: list[int]) -> list[list[int]]:
    # Wrong on purpose: forgets that a root with no children is a leaf too, so a lone root is kept.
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
    levels = []
    level = [0]
    while level:
        levels.append([value[u] for u in level])
        level = [c for u in level for c in children[u] if children[c]]
    return levels
