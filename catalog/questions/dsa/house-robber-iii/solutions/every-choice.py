def rob(root):
    def best(node):
        if node is None:
            return 0
        # Open this chest: its children stay shut, so go on from its grandchildren.
        opened = node.val
        if node.left is not None:
            opened += best(node.left.left) + best(node.left.right)
        if node.right is not None:
            opened += best(node.right.left) + best(node.right.right)
        # Skip this chest: its children are free.
        skipped = best(node.left) + best(node.right)
        most = max(opened, skipped)
        return most

    return best(root)
