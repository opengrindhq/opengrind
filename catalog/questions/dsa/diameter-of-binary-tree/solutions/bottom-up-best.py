def diameter_of_binary_tree(root):
    best = 0

    def depth(node):
        nonlocal best
        if node is None:
            return 0
        left = depth(node.left)
        right = depth(node.right)
        # bend: the longest path whose highest node is this one.
        bend = left + right
        best = max(best, bend)
        # up: what this node hands its parent, its taller side plus the edge to the parent.
        up = 1 + max(left, right)
        return up

    depth(root)
    return best
