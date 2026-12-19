def kth_smallest(root, k: int) -> int:
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        values.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    ordered = sorted(values)
    return ordered[k - 1]
