def top_view(root):
    # Wrong on purpose: depth-first order, so a deep node can claim a column first.
    seen = {}
    stack = [(root, 0)]
    while stack:
        node, col = stack.pop()
        if col not in seen:
            seen[col] = node.val
        if node.right:
            stack.append((node.right, col + 1))
        if node.left:
            stack.append((node.left, col - 1))
    return [seen[c] for c in sorted(seen)]
