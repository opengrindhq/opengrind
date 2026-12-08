def ceil_in_bst(root, key):
    values = []
    stack = []
    node = root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        values.append(node.val)
        node = node.right
    best = -1
    for v in values:
        if v >= key and (best == -1 or v < best):
            best = v
    return best
