def logical_or(tree1, tree2):
    # Wrong on purpose: when either side is a leaf, hands back the other side, even when that leaf is 1.
    if tree1.is_leaf:
        return tree2
    if tree2.is_leaf:
        return tree1
    tl, tr, bl, br = (logical_or(a, b) for a, b in zip(
        (tree1.top_left, tree1.top_right, tree1.bottom_left, tree1.bottom_right),
        (tree2.top_left, tree2.top_right, tree2.bottom_left, tree2.bottom_right)))
    if tl.is_leaf and tr.is_leaf and bl.is_leaf and br.is_leaf and tl.val == tr.val == bl.val == br.val:
        return Node(tl.val, True)
    return Node(False, False, tl, tr, bl, br)
