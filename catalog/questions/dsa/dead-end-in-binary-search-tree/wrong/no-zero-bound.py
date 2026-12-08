def is_dead_end(root):
    # Wrong on purpose: no special case for a leaf of 1, so the check always looks for 0 on its left.
    values = set()
    leaves = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        values.add(node.val)
        if node.left is None and node.right is None:
            leaves.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    for v in leaves:
        if (v - 1) in values and (v + 1) in values:
            return True
    return False
