def leftmost_leaf(root):
    stack = [root]
    while stack:
        node = stack.pop()
        if node.left is None and node.right is None:
            return node.val
        if node.right is not None:
            stack.append(node.right)
        if node.left is not None:
            stack.append(node.left)
