def largest_all_ones_subtree(tree):
    # Wrong on purpose: counts all the land in a land node's subtree, forgetting that one water node means it is no island.
    def land(node):
        if node is None:
            return 0
        return (1 if node.val == 1 else 0) + land(node.left) + land(node.right)

    best = 0
    stack = [tree]
    while stack:
        node = stack.pop()
        if node.val == 1:
            count = land(node)
            best = max(best, count)
        if node.right:
            stack.append(node.right)
        if node.left:
            stack.append(node.left)
    return best
