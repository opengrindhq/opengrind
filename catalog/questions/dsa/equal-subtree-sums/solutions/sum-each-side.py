def count_equal_subtree_sums(root) -> int:
    if root is None:
        return 0
    count = 0
    stack = [root]
    while stack:
        node = stack.pop()
        left = side_sum(node.left)
        right = side_sum(node.right)
        passes = left == node.val and right == node.val
        if passes:
            count += 1
        if node.right is not None:
            stack.append(node.right)
        if node.left is not None:
            stack.append(node.left)
    return count


def side_sum(top) -> int:
    """Add up every value in one subtree, from scratch. An empty one sums to 0."""
    total = 0
    stack = [top] if top is not None else []
    while stack:
        node = stack.pop()
        total += node.val
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return total
