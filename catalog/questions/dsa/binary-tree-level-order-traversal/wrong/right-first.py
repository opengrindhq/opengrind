def level_order(root: TreeNode) -> list[list[int]]:
    # Wrong on purpose: the tree is walked depth first with the right child visited first, so each depth comes out right to left.
    result = []
    stack = [(root, 0)] if root is not None else []
    while stack:
        node, depth = stack.pop()
        if depth == len(result):
            result.append([])
        result[depth].append(node.val)
        if node.left is not None:
            stack.append((node.left, depth + 1))
        if node.right is not None:
            stack.append((node.right, depth + 1))
    return result
