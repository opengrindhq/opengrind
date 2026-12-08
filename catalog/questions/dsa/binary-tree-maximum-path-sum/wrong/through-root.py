def max_path_sum(root: TreeNode) -> int:
    # Wrong on purpose: only paths that pass through the root are considered.
    def best_down(node):
        if node is None:
            return 0
        return max(0, node.val + max(best_down(node.left), best_down(node.right)))
    return root.val + max(0, best_down(root.left)) + max(0, best_down(root.right))
