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
    # What the tree holds if all of its left_len levels are full.
    if_full = (1 << left_len) - 1
    full = left_len == right_len
    if full:
        return if_full
    # At least one child's subtree is full and returns at once.
    left_count = count_nodes(root.left)
    right_count = count_nodes(root.right)
    total = 1 + left_count + right_count
    return total
