def lowest_common_ancestor(root, p, q):
    def holds(top, target):
        stack = [top]
        while stack:
            node = stack.pop()
            if node is target:
                return True
            if node.left is not None:
                stack.append(node.left)
            if node.right is not None:
                stack.append(node.right)
        return False

    nodes, stack = [], [(root, 0)]
    while stack:
        node, depth = stack.pop()
        nodes.append((depth, node))
        if node.left is not None:
            stack.append((node.left, depth + 1))
        if node.right is not None:
            stack.append((node.right, depth + 1))

    best, best_depth = None, -1
    for depth, node in nodes:
        if depth > best_depth and holds(node, p) and holds(node, q):
            best, best_depth = node, depth
    return best
