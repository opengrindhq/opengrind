def is_dead_end(root):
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
        # Positive values start at 1, so a leaf of 1 has nothing on its left.
        left_full = v == 1 or (v - 1) in values
        if left_full and (v + 1) in values:
            return True
    return False
