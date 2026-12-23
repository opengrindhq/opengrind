def is_balanced(root):
    # Wrong on purpose: compares only the two children of the root.
    def height(node):
        # Level by level, so a deep chain does not need deep recursion.
        h = 0
        level = [node] if node is not None else []
        while level:
            h += 1
            level = [c for n in level for c in (n.left, n.right) if c is not None]
        return h
    if root is None:
        return True
    left = height(root.left)
    right = height(root.right)
    gap = abs(left - right)
    return gap <= 1
