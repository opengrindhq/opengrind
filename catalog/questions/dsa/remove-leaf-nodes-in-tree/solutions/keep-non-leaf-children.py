def remove_leaves(tree: list[int]) -> list[list[int]]:
    # Nodes are numbered in the order the list names them, so the next entry belongs to the next node.
    value = [tree[0]]
    children = [[]]
    pos = 1
    u = -1
    while pos < len(tree):
        u += 1
        count = tree[pos]
        pos += 1
        for _ in range(count):
            value.append(tree[pos])
            pos += 1
            children.append([])
            children[u].append(len(value) - 1)
    # A node is a leaf when it has no children; leaves are simply never followed.
    if not children[0]:
        return []
    levels = []
    level = [0]
    while level:
        levels.append([value[u] for u in level])
        next_level = []
        for parent in level:
            for c in children[parent]:
                if children[c]:
                    next_level.append(c)
        level = next_level
    return levels
