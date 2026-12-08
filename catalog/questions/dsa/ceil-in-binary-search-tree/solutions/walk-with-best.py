def ceil_in_bst(root, key):
    best = -1
    node = root
    while node:
        if node.val >= key:
            best = node.val
            node = node.left
        else:
            node = node.right
    return best
