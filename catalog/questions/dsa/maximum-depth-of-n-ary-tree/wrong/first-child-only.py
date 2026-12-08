def max_depth(root):
    # Wrong on purpose: follows only the first child at every step.
    depth = 0
    node = root
    while node is not None:
        depth += 1
        node = node.children[0] if node.children else None
    return depth
