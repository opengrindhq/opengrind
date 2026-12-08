def longest_consecutive(root):
    best = 0

    def walk(node, run):
        nonlocal best
        best = max(best, run)
        for child in (node.left, node.right):
            if child is not None:
                walk(child, run + 1 if child.val == node.val + 1 else 1)

    if root is not None:
        walk(root, 1)
    return best
