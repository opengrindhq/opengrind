def max_ancestor_diff(root):
    best = 0
    # Each entry: a node, and the smallest and largest value above it. Nothing is above the root, so it gets its own.
    stack = [(root, root.val, root.val)]
    while stack:
        node, low, high = stack.pop()
        over = node.val - low
        under = high - node.val
        gap = max(over, under)
        best = max(best, gap)
        # This node is above its children, so it counts for them.
        next_low = min(low, node.val)
        next_high = max(high, node.val)
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, next_low, next_high))
    return best
