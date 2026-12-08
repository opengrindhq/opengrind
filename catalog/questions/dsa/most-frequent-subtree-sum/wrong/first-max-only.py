def find_frequent_tree_sum(root: TreeNode) -> list[int]:
    # Wrong on purpose: returns only the first sum that reaches the highest count.
    order = []
    stack = [root]
    while stack:
        node = stack.pop()
        order.append(node)
        if node.left:
            stack.append(node.left)
        if node.right:
            stack.append(node.right)
    total_of: dict[int, int] = {}
    counts: dict[int, int] = {}
    for node in reversed(order):
        total = node.val
        if node.left:
            total += total_of[id(node.left)]
        if node.right:
            total += total_of[id(node.right)]
        total_of[id(node)] = total
        counts[total] = counts.get(total, 0) + 1
    best = max(counts.values())
    for total, count in counts.items():
        if count == best:
            return [total]
    return []
