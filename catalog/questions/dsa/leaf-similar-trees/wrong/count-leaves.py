def leaf_similar(root1, root2):
    # Wrong on purpose: compares only how many leaves each tree has.
    def count(node):
        if node is None:
            return 0
        if node.left is None and node.right is None:
            return 1
        return count(node.left) + count(node.right)

    return count(root1) == count(root2)
