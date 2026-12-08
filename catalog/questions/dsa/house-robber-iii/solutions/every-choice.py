def rob(root):
    def best(node):
        if node is None:
            return 0
        take = node.val
        if node.left is not None:
            take += best(node.left.left) + best(node.left.right)
        if node.right is not None:
            take += best(node.right.left) + best(node.right.right)
        skip = best(node.left) + best(node.right)
        return max(take, skip)

    return best(root)
