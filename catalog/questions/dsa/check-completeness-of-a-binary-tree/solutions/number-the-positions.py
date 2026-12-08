def is_complete_tree(root: TreeNode) -> bool:
    # Number the nodes as a heap would: the root is 1, and a node's children are 2p and 2p + 1.
    def count(node):
        return 0 if node is None else 1 + count(node.left) + count(node.right)

    total = count(root)

    # A tree is complete exactly when every node's number is at most the total.
    def fits(node, number):
        if node is None:
            return True
        if number > total:
            return False
        return fits(node.left, 2 * number) and fits(node.right, 2 * number + 1)

    return fits(root, 1)
