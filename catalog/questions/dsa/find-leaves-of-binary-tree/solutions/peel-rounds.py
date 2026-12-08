def find_leaves(root):
    groups = []
    while root is not None:
        leaves = []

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
