def max_ancestor_diff(root):
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        values.append(node.val)
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    return max(values) - min(values)
