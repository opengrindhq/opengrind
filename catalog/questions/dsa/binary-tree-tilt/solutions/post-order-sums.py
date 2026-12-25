def find_tilt(root):
    total = 0

    def subtree_sum(node):
        nonlocal total
        if node is None:
            return 0
        left = subtree_sum(node.left)
        right = subtree_sum(node.right)
        tilt = abs(left - right)
        total += tilt
        subtree = left + right + node.val
        return subtree

    subtree_sum(root)
    return total
