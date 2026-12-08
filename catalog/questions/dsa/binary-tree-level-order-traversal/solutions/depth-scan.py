def level_order(root: TreeNode) -> list[list[int]]:
    result = []
    depth = 0
    while True:
        values = []
        stack = [(root, 0)] if root is not None else []
        while stack:
            node, here = stack.pop()
            if here == depth:
                values.append(node.val)
            # The right child goes on first so the left child is popped first: same-depth values come out left to right.
            for child in (node.right, node.left):
                if child is not None:
                    stack.append((child, here + 1))
        if not values:
            return result
        result.append(values)
        depth += 1
