def max_between(root, x, y):
    low, high = min(x, y), max(x, y)
    best = None
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        value = node.val
        if low <= value <= high and (best is None or value > best):
            best = value
        stack.append(node.left)
        stack.append(node.right)
    return best
