def bst_to_gst(root):
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        values.append(node.val)
        stack.append(node.left)
        stack.append(node.right)
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        original = node.val
        node.val = original + sum(v for v in values if v > original)
        stack.append(node.left)
        stack.append(node.right)
    return root
