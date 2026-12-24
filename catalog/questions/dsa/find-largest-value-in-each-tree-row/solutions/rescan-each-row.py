def largest_values(root):
    result = []
    depth = 0
    while True:
        best = None
        stack = [(root, 0)] if root is not None else []
        while stack:
            node, here = stack.pop()
            if here == depth and (best is None or node.val > best):
                best = node.val
            for child in (node.left, node.right):
                if child is not None:
                    stack.append((child, here + 1))
        # No node is this deep, so the row above was the last one.
        if best is None:
            return result
        result.append(best)
        depth += 1
