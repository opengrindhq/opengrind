def is_cousins(root: TreeNode, x: int, y: int) -> bool:
    # Wrong on purpose: compares only the parents, so nodes at different depths count as cousins.
    parent = {}

    def walk(node, p):
        if node is None:
            return
        parent[node.val] = p
        child_parent = node.val
        walk(node.left, child_parent)
        walk(node.right, child_parent)

    walk(root, None)
    return parent[x] != parent[y]
