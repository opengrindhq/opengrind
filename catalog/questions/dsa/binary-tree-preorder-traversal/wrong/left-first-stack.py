def preorder_traversal(root):
    # Wrong on purpose: the left child is pushed first, so the right subtree is visited first.
    result = []
    stack = [] if root is None else [root]
    while stack:
        node = stack.pop()
        result.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return result
