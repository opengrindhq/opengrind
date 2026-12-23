def diameter_of_binary_tree(root):
    # The most nodes on a way down from node, which is also the edges from its parent down to there.
    def height(node):
        if node is None:
            return 0
        return 1 + max(height(node.left), height(node.right))

    def best(node):
        if node is None:
            return 0
        left = height(node.left)
        right = height(node.right)
        # bend: the longest path whose highest node is this one.
        bend = left + right
        return max(bend, best(node.left), best(node.right))

    return best(root)
