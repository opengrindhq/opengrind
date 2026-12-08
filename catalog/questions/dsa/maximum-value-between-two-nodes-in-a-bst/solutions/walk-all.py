def max_between(root, x, y):
    low, high = min(x, y), max(x, y)
    best = None
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        if low <= node.val <= high and (best is None or node.val > best):
            best = node.val
        stack.append(node.left)
        stack.append(node.right)
    return best
