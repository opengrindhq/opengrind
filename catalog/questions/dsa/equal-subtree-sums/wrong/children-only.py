def count_equal_subtree_sums(root) -> int:
    # Wrong on purpose: reads only the two children's own values, not everything below them.
    if root is None:
        return 0
    count = 0
    stack = [root]
    while stack:
        node = stack.pop()
        left = node.left.val if node.left is not None else 0
        right = node.right.val if node.right is not None else 0
        if left == node.val and right == node.val:
            count += 1
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return count
