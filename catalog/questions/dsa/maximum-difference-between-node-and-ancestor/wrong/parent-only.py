def max_ancestor_diff(root):
    best = 0
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                gap = abs(node.val - child.val)
                best = max(best, gap)
                stack.append(child)
    return best
