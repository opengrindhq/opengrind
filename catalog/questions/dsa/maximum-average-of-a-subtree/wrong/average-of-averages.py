def max_average(root: TreeNode) -> float:
    # Wrong on purpose: each node keeps only its average, so the node counts are lost.
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    averages = {}
    best = float('-inf')
    for node in reversed(order):
        total = node.val
        parts = 1
        if node.left is not None:
            total += averages[id(node.left)]
            parts += 1
        if node.right is not None:
            total += averages[id(node.right)]
            parts += 1
        average = total / parts
        averages[id(node)] = average
        best = max(best, average)
    return best
