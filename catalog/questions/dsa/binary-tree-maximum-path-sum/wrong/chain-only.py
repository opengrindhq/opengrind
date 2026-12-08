def max_path_sum(root: TreeNode) -> int:
    # Wrong on purpose: a path never bends, so it only goes straight down from a node.
    best = [root.val]

    def walk(node):
        if node is None:
            return None
        below = [c for c in (walk(node.left), walk(node.right)) if c is not None]
        chain = node.val + max(below + [0])
        best[0] = max(best[0], chain)
        return chain

    walk(root)
    return best[0]
