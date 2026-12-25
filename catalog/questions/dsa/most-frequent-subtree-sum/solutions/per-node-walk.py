def subtree_values(top: TreeNode) -> list[int]:
    values = []
    stack = [top]
    while stack:
        current = stack.pop()
        values.append(current.val)
        if current.left:
            stack.append(current.left)
        if current.right:
            stack.append(current.right)
    return values


def find_frequent_tree_sum(root: TreeNode) -> list[int]:
    counts: dict[int, int] = {}
    stack = [root]
    while stack:
        node = stack.pop()
        walked = subtree_values(node)  # the whole subtree, read again for every node above it too
        total = sum(walked)
        count = counts.get(total, 0) + 1
        counts[total] = count
        if node.left:
            stack.append(node.left)
        if node.right:
            stack.append(node.right)
    best = max(counts.values())
    return [total for total, count in counts.items() if count == best]
