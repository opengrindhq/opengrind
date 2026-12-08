def path_sum(root, target_sum: int) -> int:
    # Wrong on purpose: counts only the paths that start at the root.
    if root is None:
        return 0
    found = 0
    stack = [(root, 0)]
    while stack:
        node, above = stack.pop()
        total = above + node.val
        if total == target_sum:
            found += 1
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, total))
    return found
