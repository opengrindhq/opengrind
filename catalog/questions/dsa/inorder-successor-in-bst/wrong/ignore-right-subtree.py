def inorder_successor(root, p):
    candidate = None
    node = root
    # Wrong: the walk stops at p, so p's right subtree is never searched.
    while node is not None and node.val != p.val:
        if node.val > p.val:
            candidate = node
            node = node.left
        else:
            node = node.right
    return candidate
