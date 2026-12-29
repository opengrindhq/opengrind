def remove_leaves(tree: list[int]) -> list[list[int]]:
    # Nodes are numbered in the order the list names them. Node u's entry is its child count and its children's values.
    value = [tree[0]]
    depth = [0]
    levels = []
    u = 0
    while u < len(value):
        node = value[u]
        # Entries have different lengths, so step over the u entries before this one.
        pos = 1
        for _ in range(u):
            pos += 1 + tree[pos]
        count = tree[pos]
        for j in range(count):
            value.append(tree[pos + 1 + j])
            depth.append(depth[u] + 1)
        # A count of 0 is a leaf, so it is left out.
        if count > 0:
            if depth[u] == len(levels):
                levels.append([])
            levels[depth[u]].append(node)
        u += 1
    return levels
