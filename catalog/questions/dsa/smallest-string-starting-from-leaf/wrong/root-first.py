def smallest_from_leaf(root) -> str:
    # Wrong on purpose: spells each word from the root down to the leaf.
    best = None
    stack = [(root, "")]
    while stack:
        node, path = stack.pop()
        path = path + chr(ord("a") + node.val)
        if node.left is None and node.right is None:
            if best is None or path < best:
                best = path
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, path))
    return best
