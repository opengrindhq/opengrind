def count_equal_subtree_sums(root) -> int:
    # Wrong on purpose: only nodes with two children are tested, so leaves never count.
    count = 0

    def total(node):
        nonlocal count
        if node is None:
            return 0
        left = total(node.left)
        right = total(node.right)
        if node.left is not None and node.right is not None and left == node.val and right == node.val:
            count += 1
        return node.val + left + right

    total(root)
    return count
