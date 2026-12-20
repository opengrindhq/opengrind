def is_same_tree(p, q):
    # p and q are the nodes in one place of the two trees; None is an empty place.
    if not p or not q:
        # Two empty places agree; a node against an empty place does not.
        return p is q
    return p.val == q.val and is_same_tree(p.left, q.left) and is_same_tree(p.right, q.right)
