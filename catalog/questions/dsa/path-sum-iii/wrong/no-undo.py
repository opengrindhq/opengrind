def path_sum(root, target_sum: int) -> int:
    # Wrong on purpose: totals are never removed from the counts when the walk leaves a node.
    counts = {0: 1}
    found = 0
    stack = [(root, 0)] if root is not None else []
    while stack:
        node, above = stack.pop()
        total = above + node.val
        need = total - target_sum
        hits = counts.get(need, 0)
        found += hits
        counts[total] = counts.get(total, 0) + 1
        for child in (node.right, node.left):
            if child is not None:
                stack.append((child, total))
    return found
