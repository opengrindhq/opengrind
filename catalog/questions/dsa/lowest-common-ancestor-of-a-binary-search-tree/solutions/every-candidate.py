def lowest_common_ancestor(root, p, q):
    def holds(top, target):
        waiting = [top]
        while waiting:
            cur = waiting.pop()
            if cur is target:
                return True
            if cur.left is not None:
                waiting.append(cur.left)
            if cur.right is not None:
                waiting.append(cur.right)
        return False

    nodes, stack = [], [(root, 0)]
    while stack:
        node, depth = stack.pop()
        nodes.append((depth, node))
        if node.left is not None:
            stack.append((node.left, depth + 1))
        if node.right is not None:
            stack.append((node.right, depth + 1))

    best, deepest = None, -1
    for depth, node in nodes:
        deeper = depth > deepest  # only a deeper node can beat the best so far
        found = deeper and holds(node, p)  # p is in this node's subtree
        both = found and holds(node, q)  # and so is q
        if both:
            best, deepest = node, depth
    return best
