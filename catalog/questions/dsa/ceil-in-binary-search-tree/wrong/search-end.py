def ceil_in_bst(root, key):
    node = root
    last = None
    while node:
        last = node
        node = node.left if key < node.val else node.right
    if last is not None and last.val >= key:
        return last.val
    return -1
