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
        return (1 << left_len) - 1
    # Forgets the right subtree, which can hold nodes of the last level.
    return 1 + count_nodes(root.left)
