def replace_value_in_tree(root):
    # Record every node with its depth and parent.
    found = []
    stack = [(root, 0, None)]
    while stack:
        node, depth, parent = stack.pop()
        found.append((node, depth, parent))
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, depth + 1, node))
    # Work out every new value before writing any, so each total reads original values.
    totals = []
    for node, depth, parent in found:
        cousins = [
            other for other, other_depth, other_parent in found
            if other_depth == depth and other_parent is not parent
        ]
        total = sum(cousin.val for cousin in cousins)
        totals.append(total)
    for (node, _, _), total in zip(found, totals):
        node.val = total
    return root
