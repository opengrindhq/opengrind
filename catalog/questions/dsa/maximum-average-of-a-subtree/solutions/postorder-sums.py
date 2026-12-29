def max_average(root: TreeNode) -> float:
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    sums = {}
    sizes = {}
    best = float('-inf')
    for node in reversed(order):
        total = node.val
        count = 1
        if node.left is not None:
            total += sums[id(node.left)]
            count += sizes[id(node.left)]
        if node.right is not None:
            total += sums[id(node.right)]
            count += sizes[id(node.right)]
        sums[id(node)] = total
        sizes[id(node)] = count
        average = total / count
        best = max(best, average)
    return best
