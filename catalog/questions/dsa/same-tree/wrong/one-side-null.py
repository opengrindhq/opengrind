def is_same_tree(p, q):
    # Wrong on purpose: a missing side counts as a match.
    if not p or not q:
        return True
    return p.val == q.val and is_same_tree(p.left, q.left) and is_same_tree(p.right, q.right)
