def check_children_sum(root):
    # Wrong on purpose: nodes with only one child are never checked.
    stack = [root]
    while stack:
        node = stack.pop()
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
        if node.left is not None and node.right is not None:
            if node.val != node.left.val + node.right.val:
                return False
    return True
