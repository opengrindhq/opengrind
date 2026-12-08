def encode_nary(tokens: list[int]) -> TreeNode:
    # Wrong on purpose: only left pointers are set, so every later sibling is never attached.
    root_label = tokens[0]
    nodes = {root_label: TreeNode(root_label, None, None)}
    order = [root_label]
    pos = 1
    for parent in order:
        children = []
        while tokens[pos] != -1:
            children.append(tokens[pos])
            pos += 1
        pos += 1
        if not children:
            continue
        for c in children:
            nodes[c] = TreeNode(c, None, None)
        nodes[parent].left = nodes[children[0]]
        order.extend(children)
    return nodes[root_label]
