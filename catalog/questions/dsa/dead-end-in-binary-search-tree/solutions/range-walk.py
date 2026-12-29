def is_dead_end(root):
    # Each entry is a node and the range of values that fit in its place: low to high, both included.
    # Positive values start at 1 and have no upper limit.
    stack = [(root, 1, float("inf"))] if root is not None else []
    while stack:
        node, low, high = stack.pop()
        if node.left is None and node.right is None:
            # Only the leaf's own value fits here, so nothing is left for a child.
            if low == high:
                return True
        # Going left ends the range just below this value; going right starts it just above.
        if node.left is not None:
            stack.append((node.left, low, node.val - 1))
        if node.right is not None:
            stack.append((node.right, node.val + 1, high))
    return False
