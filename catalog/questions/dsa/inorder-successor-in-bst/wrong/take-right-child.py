def inorder_successor(root, p):
    # Wrong: the right child is taken as the answer without checking for a smaller value below it.
    if p.right is not None:
        return p.right
    candidate = None
    node = root
    while node is not None:
        if node.val > p.val:
            candidate = node
            node = node.left
        else:
            node = node.right
    return candidate
