def largest_values(root):
    result = []
    depth = 0
    while True:
        best = None
        stack = [(root, 0)] if root is not None else []
        while stack:
            node, d = stack.pop()
            if d == depth and (best is None or node.val > best):
                best = node.val
            if node.left is not None:
                stack.append((node.left, d + 1))
            if node.right is not None:
                stack.append((node.right, d + 1))
        if best is None:
            return result
        result.append(best)
        depth += 1
