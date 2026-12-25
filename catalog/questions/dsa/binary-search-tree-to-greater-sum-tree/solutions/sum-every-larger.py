def bst_to_gst(root):
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        values.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    stack = [root]
    while stack:
        node = stack.pop()
        original = node.val
        larger = [v for v in values if v > original]
        added = sum(larger)
        node.val = original + added
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return root
