def is_valid_bst(root):
    # Each entry is a node and the open range its value must fall strictly inside: above low, below high.
    stack = [(root, float("-inf"), float("inf"))]
    while stack:
        node, low, high = stack.pop()
        if not low < node.val < high:
            return False
        # Going left caps the range at this value; going right raises its floor to it.
        # The right child goes on first, so the left child comes off first.
        if node.right is not None:
            stack.append((node.right, node.val, high))
        if node.left is not None:
            stack.append((node.left, low, node.val))
    return True
