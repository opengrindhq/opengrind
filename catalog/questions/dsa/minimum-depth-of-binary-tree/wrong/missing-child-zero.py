def min_depth(root):
    def nearest(node):
        if node is None:
            return 0
        left = nearest(node.left)
        right = nearest(node.right)
        # Wrong on purpose: a missing child counts as depth 0.
        below = min(left, right)
        depth = 1 + below
        return depth

    return nearest(root)
