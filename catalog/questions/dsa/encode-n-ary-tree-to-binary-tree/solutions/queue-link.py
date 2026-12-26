def encode_nary(tokens: list[int]) -> TreeNode:
    # Each parent's group follows the previous one, so one pass over the list links every node.
    root_label = tokens[0]
    root = TreeNode(root_label, None, None)
    nodes = {root_label: root}
    order = [root_label]
    pos = 1
    for parent in order:
        node = nodes[parent]
        children = []
        while tokens[pos] != -1:
            children.append(tokens[pos])
            pos += 1
        pos += 1
        if not children:
            continue
        for c in children:
            nodes[c] = TreeNode(c, None, None)
        node.left = nodes[children[0]]
        for a, b in zip(children, children[1:]):
            nodes[a].right = nodes[b]
        order.extend(children)
    return root
