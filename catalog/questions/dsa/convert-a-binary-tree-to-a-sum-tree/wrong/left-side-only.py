def to_sum_tree(root):
    def convert(node):
        if node is None:
            return 0
        original = node.val
        left = convert(node.left)
        right = convert(node.right)
        node.val = left
        return original + left + right

    convert(root)
    return root
