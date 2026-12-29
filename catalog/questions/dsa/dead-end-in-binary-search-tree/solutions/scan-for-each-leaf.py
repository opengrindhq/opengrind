def is_dead_end(root):
    leaves = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        if node.left is None and node.right is None:
            leaves.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    for v in leaves:
        below = v - 1
        above = v + 1
        # Positive values start at 1, so a leaf of 1 has nothing on its left.
        left_full = v == 1
        right_full = False
        # Walk the whole tree again, looking for the two neighbouring values.
        stack = [root]
        while stack:
            node = stack.pop()
            if node.val == below:
                left_full = True
            if node.val == above:
                right_full = True
            if node.left is not None:
                stack.append(node.left)
            if node.right is not None:
                stack.append(node.right)
        if left_full and right_full:
            return True
    return False
