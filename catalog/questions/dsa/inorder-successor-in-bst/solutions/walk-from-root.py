def inorder_successor(root, p):
    candidate = None
    node = root
    while node is not None:
        if node.val > p.val:
            candidate = node
            node = node.left
        else:
            node = node.right
    return candidate
