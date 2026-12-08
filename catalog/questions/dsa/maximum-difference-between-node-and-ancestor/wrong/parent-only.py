def max_ancestor_diff(root):
    best = 0
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                best = max(best, abs(node.val - child.val))
                stack.append(child)
    return best
