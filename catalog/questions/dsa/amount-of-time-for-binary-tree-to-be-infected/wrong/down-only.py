def amount_of_time(root, start: int) -> int:
    # Wrong on purpose: only the start's own subtree is searched, never upward through its parent.
    stack = [root]
    start_node = None
    while stack:
        node = stack.pop()
        if node.val == start:
            start_node = node
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    best = 0
    frontier = [(start_node, 0)]
    while frontier:
        node, d = frontier.pop()
        best = max(best, d)
        for child in (node.left, node.right):
            if child is not None:
                frontier.append((child, d + 1))
    return best
