def find_second_minimum_value(root):
    # Wrong on purpose: looks only at the two children of the root.
    bigger = [c.val for c in (root.left, root.right) if c is not None and c.val > root.val]
    return min(bigger) if bigger else -1
