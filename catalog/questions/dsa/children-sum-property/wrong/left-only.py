def check_children_sum(root):
    # Wrong on purpose: only the left child is compared with its parent.
    stack = [root]
    while stack:
        node = stack.pop()
        if node.left is not None:
            if node.val != node.left.val:
                return False
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return True
