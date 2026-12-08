def kth_smallest(root, k: int) -> int:
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        values.append(node.val)
        stack.append(node.left)
        stack.append(node.right)
    return sorted(values)[k - 1]
