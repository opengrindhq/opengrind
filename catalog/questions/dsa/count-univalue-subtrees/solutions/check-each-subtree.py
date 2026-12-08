def count_univalue_subtrees(root):
    def same_as(node, value):
        if node is None:
            return True
        return node.val == value and same_as(node.left, value) and same_as(node.right, value)

    def count(node):
        if node is None:
            return 0
        return (1 if same_as(node, node.val) else 0) + count(node.left) + count(node.right)

    return count(root)
