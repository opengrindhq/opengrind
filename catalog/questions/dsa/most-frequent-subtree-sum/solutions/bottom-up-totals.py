def find_frequent_tree_sum(root: TreeNode) -> list[int]:
    # Parents come before their children in this order, so reversing it handles children first.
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
        left = total_of[id(node.left)] if node.left else 0
        right = total_of[id(node.right)] if node.right else 0
        total = node.val + left + right
        total_of[id(node)] = total
        count = counts.get(total, 0) + 1
        counts[total] = count
    best = max(counts.values())
    return [total for total, count in counts.items() if count == best]
