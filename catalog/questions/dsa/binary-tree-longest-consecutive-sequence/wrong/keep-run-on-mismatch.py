def longest_consecutive(root):
    best = 0

    def walk(node, run):
        nonlocal best
        best = max(best, run)
        next_value = node.val + 1
        for child in (node.left, node.right):
            if child is not None:
                # Wrong: a break in the sequence keeps the old run instead of starting at one.
                walk(child, run + 1 if child.val == next_value else run)

    if root is not None:
        walk(root, 1)
    return best
