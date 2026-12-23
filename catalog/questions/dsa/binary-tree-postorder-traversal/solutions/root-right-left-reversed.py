def postorder_traversal(root):
    mirrored = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        mirrored.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    result = mirrored[::-1]
    return result
