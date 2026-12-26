def quarters(node):
    if node.is_leaf:
        return [Node(False, True) for _ in range(4)]
    return [node.top_left, node.top_right, node.bottom_left, node.bottom_right]


def logical_or(tree1, tree2):
    # Wrong on purpose: pairs the quarters but never replaces four matching leaves with one.
    if tree1.is_leaf and tree1.val:
        return tree1
    if tree2.is_leaf and tree2.val:
        return tree2
    if tree1.is_leaf and tree2.is_leaf:
        return tree1
    tl, tr, bl, br = (logical_or(a, b) for a, b in zip(quarters(tree1), quarters(tree2)))
    return Node(False, False, tl, tr, bl, br)
