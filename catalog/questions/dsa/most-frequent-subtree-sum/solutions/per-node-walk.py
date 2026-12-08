def subtree_total(node: TreeNode) -> int:
    total = 0
    stack = [node]
    while stack:
        current = stack.pop()
        total += current.val
        if current.left:
            stack.append(current.left)
        if current.right:
            stack.append(current.right)
    return total


def find_frequent_tree_sum(root: TreeNode) -> list[int]:
    counts: dict[int, int] = {}
    stack = [root]
    while stack:
        node = stack.pop()
        total = subtree_total(node)
        counts[total] = counts.get(total, 0) + 1
        if node.left:
            stack.append(node.left)
        if node.right:
            stack.append(node.right)
    best = max(counts.values())
    return [total for total, count in counts.items() if count == best]
