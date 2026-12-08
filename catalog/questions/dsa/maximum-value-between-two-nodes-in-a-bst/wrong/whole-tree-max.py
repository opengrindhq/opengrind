def max_between(root, x, y):
    # Wrong on purpose: returns the largest value in the whole tree and ignores X and Y.
    def biggest(node):
        if node is None:
            return -1
        return max(node.val, biggest(node.left), biggest(node.right))
    return biggest(root)
