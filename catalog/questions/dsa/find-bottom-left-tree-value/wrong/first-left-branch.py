def find_bottom_left_value(root):
    # Wrong on purpose: keep going left from the root and assume the node where the left branch ends is the answer.
    node = root
    while node.left is not None:
        node = node.left
    return node.val
