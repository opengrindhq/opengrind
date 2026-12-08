def find_target(root, k):
    # Wrong on purpose: every value is checked against the whole collection, including itself.
    values = set()
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        values.add(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return any(k - v in values for v in values)
