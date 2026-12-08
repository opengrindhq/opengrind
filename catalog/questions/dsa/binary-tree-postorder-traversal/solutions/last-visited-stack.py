def postorder_traversal(root):
    result = []
    stack = []
    node = root
    last = None  # the node recorded most recently
    while stack or node is not None:
        while node is not None:
            stack.append(node)
            node = node.left
        top = stack[-1]
        if top.right is not None and top.right is not last:
            node = top.right
        else:
            result.append(top.val)
            last = stack.pop()
    return result
