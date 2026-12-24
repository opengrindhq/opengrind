def is_cousins(root: TreeNode, x: int, y: int) -> bool:
    # Wrong on purpose: compares only the depths, so siblings count as cousins.
    depth = {}

    def walk(node, d):
        if node is None:
            return
        depth[node.val] = d
        child_depth = d + 1
        walk(node.left, child_depth)
        walk(node.right, child_depth)

    walk(root, 0)
    return depth[x] == depth[y]
