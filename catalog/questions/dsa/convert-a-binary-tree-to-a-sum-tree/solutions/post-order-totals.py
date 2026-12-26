def to_sum_tree(root):
    def convert(node):
        # Returns the total of this subtree's original values.
        if node is None:
            return 0
        original = node.val
        left = convert(node.left)
        right = convert(node.right)
        new_value = left + right
        total = original + left + right
        node.val = new_value
        return total

    convert(root)
    return root
