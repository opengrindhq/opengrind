def subtree_with_all_deepest(root):
    def walk(node):
        # Returns (height of this subtree, root of the smallest subtree holding all its deepest nodes).
        if node is None:
            return 0, None
        lh, lnode = walk(node.left)
        rh, rnode = walk(node.right)
        if lh > rh:
            return lh + 1, lnode
        if rh > lh:
            return rh + 1, rnode
        # Both sides reach the same depth, so only this node holds all the deepest nodes.
        return lh + 1, node

    return walk(root)[1]
