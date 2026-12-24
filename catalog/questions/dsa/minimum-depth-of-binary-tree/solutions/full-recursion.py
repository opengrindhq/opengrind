def min_depth(root):
    # The fewest nodes on a way down from node to a leaf, node itself included.
    def nearest(node):
        if node is None:
            return 0
        left = nearest(node.left)
        right = nearest(node.right)
        # A missing side has no leaf in it, so its 0 must not be taken.
        if node.left is None:
            below = right
        elif node.right is None:
            below = left
        else:
            below = min(left, right)
        depth = 1 + below
        return depth

    return nearest(root)
