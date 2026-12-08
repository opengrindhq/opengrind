def largest_all_ones_subtree(tree):
    # Wrong on purpose: counts every land block below a land node, forgetting that water breaks the island.
    def land(node):
        if node is None:
            return 0
        return (1 if node.val == 1 else 0) + land(node.left) + land(node.right)

    best = 0
    stack = [tree]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        if node.val == 1:
            best = max(best, land(node))
        stack.append(node.left)
        stack.append(node.right)
    return best
