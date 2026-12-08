def is_cousins(root: TreeNode, x: int, y: int) -> bool:
    # Wrong on purpose: compares only the parents, so nodes at different depths count as cousins.
    parent = {}

    def walk(node, p):
        if node is None:
            return
        parent[node.val] = p
        walk(node.left, node.val)
        walk(node.right, node.val)

    walk(root, None)
    return parent[x] != parent[y]
