def is_full_binary_tree(root):
    # Wrong on purpose: only notices a left child that has no right partner.
    stack = [root]
    while stack:
        node = stack.pop()
        if node.left is not None and node.right is None:
            return False
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return True
