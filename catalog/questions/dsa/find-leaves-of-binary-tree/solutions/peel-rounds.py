def find_leaves(root):
    groups = []
    while root is not None:
        leaves = []

        # Returns what is left of the tree under node: nothing, when node is a leaf.
        def cut(node):
            if node is None:
                return None
            if node.left is None and node.right is None:
                leaves.append(node.val)
                return None
            node.left = cut(node.left)
            node.right = cut(node.right)
            return node

        root = cut(root)
        groups.append(leaves)
    return groups
