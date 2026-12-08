def is_full_binary_tree(root):
    stack = [root]
    while stack:
        node = stack.pop()
        if (node.left is None) != (node.right is None):
            return False
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return True
