def level_order(root):
    # Wrong on purpose: a stack walk that fills each depth as it goes, so siblings land in reverse order.
    if root is None:
        return []
    levels = []
    stack = [(root, 0)]
    while stack:
        node, depth = stack.pop()
        if depth == len(levels):
            levels.append([])
        levels[depth].append(node.val)
        for child in node.children:
            stack.append((child, depth + 1))
    return levels
