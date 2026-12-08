def has_path_sum(root, target_sum: int) -> bool:
    # Wrong on purpose: stops at any node whose running total hits the target, leaves or not.
    if root is None:
        return False
    stack = [(root, 0)]
    while stack:
        node, sofar = stack.pop()
        total = sofar + node.val
        if total == target_sum:
            return True
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, total))
    return False
