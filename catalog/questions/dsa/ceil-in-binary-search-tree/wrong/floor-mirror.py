def ceil_in_bst(root, key):
    best = -1
    node = root
    while node:
        if node.val <= key:
            best = node.val
            node = node.right
        else:
            node = node.left
    return best
