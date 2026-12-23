def path_sum(root, target_sum: int) -> int:
    # counts[t] is how many times running total t occurs above the current node. The 0 is the total above the root.
    counts = {0: 1}
    found = 0
    stack = [(root, 0, True)] if root is not None else []
    while stack:
        node, above, entering = stack.pop()
        total = above + node.val
        if entering:
            need = total - target_sum  # a path ending here matches if the total above its start is this
            hits = counts[need] if need in counts else 0
            found += hits
            counts[total] = counts.get(total, 0) + 1
            stack.append((node, above, False))  # comes back up after everything below the node
            for child in (node.right, node.left):
                if child is not None:
                    stack.append((child, total, True))
        else:
            counts[total] -= 1  # no node still to come is below this one
    return found
