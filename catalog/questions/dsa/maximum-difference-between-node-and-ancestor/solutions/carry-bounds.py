def max_ancestor_diff(root):
    best = 0
    # Each entry: a node, and the smallest and largest value on the path above it, counting the node itself.
    stack = [(root, root.val, root.val)]
    while stack:
        node, low, high = stack.pop()
        best = max(best, node.val - low, high - node.val)
        low, high = min(low, node.val), max(high, node.val)
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, low, high))
    return best
