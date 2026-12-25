def level_order_bottom(root: TreeNode) -> list[list[int]]:
    if root is None:
        return []
    groups = []
    depth = 0
    while True:
        # One walk from the root, which keeps only the values at this depth.
        values = []
        stack = [(root, 0)]
        while stack:
            node, here = stack.pop()
            if here == depth:
                values.append(node.val)
            else:
                # Push right first so the left child is popped first and the group stays left to right.
                if node.right:
                    stack.append((node.right, here + 1))
                if node.left:
                    stack.append((node.left, here + 1))
        if not values:
            break
        groups.append(values)
        depth += 1
    groups.reverse()
    return groups
