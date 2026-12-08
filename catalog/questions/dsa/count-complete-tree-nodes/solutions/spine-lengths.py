def count_nodes(root):
    if root is None:
        return 0
    left_len, right_len = 0, 0
    node = root
    while node is not None:
        left_len += 1
        node = node.left
    node = root
    while node is not None:
        right_len += 1
        node = node.right
    if left_len == right_len:
        # Every level is full, so the count is 2^height - 1.
        return (1 << left_len) - 1
    # One child's subtree is full and returns at once; the other is complete, so recurse into both.
    return 1 + count_nodes(root.left) + count_nodes(root.right)
