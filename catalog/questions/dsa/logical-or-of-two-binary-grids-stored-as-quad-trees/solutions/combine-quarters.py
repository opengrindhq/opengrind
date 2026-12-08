def quarters(node):
    # A leaf of 0 stands for four leaves of 0.
    if node.is_leaf:
        return [Node(False, True) for _ in range(4)]
    return [node.top_left, node.top_right, node.bottom_left, node.bottom_right]


def logical_or(tree1, tree2):
    if tree1.is_leaf and tree1.val:
        return tree1
    if tree2.is_leaf and tree2.val:
        return tree2
    if tree1.is_leaf and tree2.is_leaf:
        return tree1
    tl, tr, bl, br = (logical_or(a, b) for a, b in zip(quarters(tree1), quarters(tree2)))
    if tl.is_leaf and tr.is_leaf and bl.is_leaf and br.is_leaf and tl.val == tr.val == bl.val == br.val:
        return Node(tl.val, True)
    return Node(False, False, tl, tr, bl, br)
