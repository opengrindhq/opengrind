def distance_between_nodes(root, a: int, b: int) -> int:
    # Wrong on purpose: adds the two depths, as if every path went through the root.
    depth = {}
    stack = [(root, 0)]
    while stack:
        node, d = stack.pop()
        depth[node.val] = d
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, d + 1))
    return depth[a] + depth[b]
