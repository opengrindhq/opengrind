def path_sum(root, target_sum: int) -> int:
    # Wrong on purpose: the empty running total is never recorded, so paths that start at the root are missed.
    counts = {}
    found = 0
    stack = [(root, 0, True)] if root is not None else []
    while stack:
        node, value, entering = stack.pop()
        if entering:
            total = value + node.val
            found += counts.get(total - target_sum, 0)
            counts[total] = counts.get(total, 0) + 1
            stack.append((node, total, False))
            for child in (node.right, node.left):
                if child is not None:
                    stack.append((child, total, True))
        else:
            counts[value] -= 1
    return found
