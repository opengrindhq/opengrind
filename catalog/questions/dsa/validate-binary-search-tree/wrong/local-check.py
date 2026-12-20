def is_valid_bst(root):
    # Wrong on purpose: each node is only compared with its own two children.
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        if node.left is not None and node.left.val >= node.val:
            return False
        if node.right is not None and node.right.val <= node.val:
            return False
        # The right child goes on first, so the left child comes off first.
        for child in (node.right, node.left):
            if child is not None:
                stack.append(child)
    return True
