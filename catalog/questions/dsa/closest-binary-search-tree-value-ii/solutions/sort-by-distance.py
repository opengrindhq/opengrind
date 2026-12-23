def closest_k_values(root, target, k):
    # How far each value is from the target.
    gaps = {}
    stack = [root]
    while stack:
        node = stack.pop()
        gap = abs(node.val - target)
        gaps[node.val] = gap
        if node.left:
            stack.append(node.left)
        if node.right:
            stack.append(node.right)
    # Nearest value first.
    ordered = sorted(gaps, key=gaps.get)
    return ordered[:k]
