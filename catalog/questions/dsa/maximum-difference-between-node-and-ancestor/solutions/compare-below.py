def max_ancestor_diff(root):
    # For every node, compare it with every node below it.
    best = 0
    stack = [root]
    while stack:
        top = stack.pop()
        below = [top.left, top.right]
        while below:
            node = below.pop()
            if node is not None:
                best = max(best, abs(top.val - node.val))
                below.append(node.left)
                below.append(node.right)
        if top.left is not None:
            stack.append(top.left)
        if top.right is not None:
            stack.append(top.right)
    return best
