def prune_tree(root):
    # The nodes the latest search looked at.
    seen = []

    def has_one(node):
        # Is there a 1 in this subtree? The search stops at the first one it meets.
        if node is None:
            return False
        seen.append(node)
        return node.val == 1 or has_one(node.left) or has_one(node.right)

    def prune(node):
        # Returns the node if its subtree holds a 1, otherwise None.
        if node is None:
            return None
        seen.clear()
        found = has_one(node)
        if not found:
            return None
        node.left = prune(node.left)
        node.right = prune(node.right)
        return node

    return prune(root)
