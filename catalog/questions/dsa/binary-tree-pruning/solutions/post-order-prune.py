def prune_tree(root):
    def prune(node):
        # Returns the node if it stays, otherwise None. Both children are settled first.
        if node is None:
            return None
        node.left = prune(node.left)
        node.right = prune(node.right)
        keep = node.val == 1 or node.left is not None or node.right is not None
        return node if keep else None

    return prune(root)
