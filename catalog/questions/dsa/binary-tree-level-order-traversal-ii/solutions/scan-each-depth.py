def level_order_bottom(root: TreeNode) -> list[list[int]]:
    if root is None:
        return []
    result = []
    depth = 0
    while True:
        row = []
        stack = [(root, 0)]
        while stack:
            node, d = stack.pop()
            if d == depth:
                row.append(node.val)
            elif d < depth:
                # Push right first so the left child is popped first and the row stays left to right.
                if node.right:
                    stack.append((node.right, d + 1))
                if node.left:
                    stack.append((node.left, d + 1))
        if not row:
            break
        result.append(row)
        depth += 1
    result.reverse()
    return result
