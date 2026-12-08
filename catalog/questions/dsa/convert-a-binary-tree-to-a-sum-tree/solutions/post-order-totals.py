def to_sum_tree(root):
    def convert(node):
        # Returns the sum of the original values in this subtree.
        if node is None:
            return 0
        original = node.val
        left = convert(node.left)
        right = convert(node.right)
        node.val = left + right
        return original + left + right

    convert(root)
    return root
