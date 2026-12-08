def smallest_from_leaf(root) -> str:
    # Wrong on purpose: prefers the shortest word, and only then the smallest.
    best = None
    stack = [(root, "")]
    while stack:
        node, path = stack.pop()
        path = path + chr(ord("a") + node.val)
        if node.left is None and node.right is None:
            word = path[::-1]
            if best is None or (len(word), word) < (len(best), best):
                best = word
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, path))
    return best
