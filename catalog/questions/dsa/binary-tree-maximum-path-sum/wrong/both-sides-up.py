def max_path_sum(root: TreeNode) -> int:
    # Wrong on purpose: a node reports both of its sides to its parent, so the "path" can fork.
    best = [root.val]

    def walk(node):
        if node is None:
            return 0
        left = max(walk(node.left), 0)
        right = max(walk(node.right), 0)
        total = node.val + left + right
        best[0] = max(best[0], total)
        return total

    walk(root)
    return best[0]
