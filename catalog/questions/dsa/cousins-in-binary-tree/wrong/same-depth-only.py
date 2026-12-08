def is_cousins(root: TreeNode, x: int, y: int) -> bool:
    # Wrong on purpose: compares only the depths, so siblings count as cousins.
    depth = {}

    def walk(node, d):
        if node is None:
            return
        depth[node.val] = d
        walk(node.left, d + 1)
        walk(node.right, d + 1)

    walk(root, 0)
    return depth[x] == depth[y]
