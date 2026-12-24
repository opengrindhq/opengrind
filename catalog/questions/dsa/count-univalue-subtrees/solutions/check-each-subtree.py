def count_univalue_subtrees(root):
    # True when every node from here down holds this value. Stops at the first that doesn't.
    def same_as(node, value):
        if node is None:
            return True
        return node.val == value and same_as(node.left, value) and same_as(node.right, value)

    def count(node):
        if node is None:
            return 0
        univalue = same_as(node, node.val)
        return (1 if univalue else 0) + count(node.left) + count(node.right)

    return count(root)
