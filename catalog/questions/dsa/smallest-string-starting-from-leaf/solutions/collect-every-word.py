def smallest_from_leaf(root) -> str:
    words = []
    stack = [(root, "")]
    while stack:
        node, above = stack.pop()
        path = above + chr(ord("a") + node.val)
        if node.left is None and node.right is None:
            words.append(path[::-1])
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, path))
    return min(words)
