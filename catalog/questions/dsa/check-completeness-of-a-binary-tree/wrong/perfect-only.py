def is_complete_tree(root: TreeNode) -> bool:
    # Wrong on purpose: accepts only perfect trees, where every node has two children or none, and every leaf is at one depth.
    leaf_depths = set()

    def walk(node, depth):
        if node is None:
            return True
        if (node.left is None) != (node.right is None):
            return False
        if node.left is None:
            leaf_depths.add(depth)
            return True
        return walk(node.left, depth + 1) and walk(node.right, depth + 1)

    return walk(root, 0) and len(leaf_depths) == 1
