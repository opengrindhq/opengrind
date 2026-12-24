def longest_consecutive(root):
    best = 0

    # Walks down from node, where run is the length of the run ending at node.
    def walk(node, run):
        nonlocal best
        best = max(best, run)
        # The value a child must hold to continue the run.
        next_value = node.val + 1
        for child in (node.left, node.right):
            if child is not None:
                walk(child, run + 1 if child.val == next_value else 1)

    if root is not None:
        walk(root, 1)
    return best
