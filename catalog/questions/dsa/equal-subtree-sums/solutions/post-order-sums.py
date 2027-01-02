def count_equal_subtree_sums(root) -> int:
    if root is None:
        return 0
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    # Parents come before their children in `order`, so walk it backwards.
    sums = {}
    count = 0
    for node in reversed(order):
        left = sums[id(node.left)] if node.left is not None else 0
        right = sums[id(node.right)] if node.right is not None else 0
        total = left + right + node.val
        sums[id(node)] = total
        passes = left == node.val and right == node.val
        if passes:
            count += 1
    return count
