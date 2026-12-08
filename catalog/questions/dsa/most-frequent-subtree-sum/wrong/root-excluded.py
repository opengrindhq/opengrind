def find_frequent_tree_sum(root: TreeNode) -> list[int]:
    # Wrong on purpose: the whole tree's sum is never counted.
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
        if node is not root:
            counts[total] = counts.get(total, 0) + 1
    if not counts:
        return []
    best = max(counts.values())
    return [total for total, count in counts.items() if count == best]
